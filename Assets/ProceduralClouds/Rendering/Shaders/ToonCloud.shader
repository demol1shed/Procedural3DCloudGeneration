// Opaque cel-shaded clouds: stepped light bands, warm/cool shadow tints and a hard rim light.
// The mesh carries the height above the condensation base in vertex colour red.
Shader "ProceduralClouds/ToonCloud"
{
    Properties
    {
        _ShadowSteps ("Shadow Steps", Range(1, 6)) = 3
        _HighlightTint ("Highlight Tint", Color) = (1, 0.97, 0.9, 1)
        _WarmShadowColor ("Warm Shadow (cloud top)", Color) = (0.72, 0.58, 0.66, 1)
        _CoolShadowColor ("Cool Shadow (cloud base)", Color) = (0.42, 0.5, 0.7, 1)
        _RimColor ("Rim Color", Color) = (1, 0.9, 0.8, 1)
        _RimPower ("Rim Power", Range(0.1, 8)) = 3
    }

    SubShader
    {
        Tags
        {
            "RenderType" = "Opaque"
            "Queue" = "Geometry"
            "RenderPipeline" = "UniversalPipeline"
        }

        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

        // Declared once so every pass sees the same layout, as the SRP Batcher requires.
        CBUFFER_START(UnityPerMaterial)
            half _ShadowSteps;
            half4 _HighlightTint;
            half4 _WarmShadowColor;
            half4 _CoolShadowColor;
            half4 _RimColor;
            half _RimPower;
        CBUFFER_END
        ENDHLSL

        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode" = "UniversalForward" }

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag

            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile_fragment _ _SHADOWS_SOFT
            #pragma multi_compile_fragment _ _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Fog.hlsl"

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
                half4 color : COLOR;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                half3 normalWS : TEXCOORD1;
                half height : TEXCOORD2;
            };

            Varyings Vert(Attributes input)
            {
                Varyings output;
                output.positionWS = TransformObjectToWorld(input.positionOS.xyz);
                output.positionCS = TransformWorldToHClip(output.positionWS);
                output.normalWS = TransformObjectToWorldNormal(input.normalOS);
                output.height = input.color.r;
                return output;
            }

            // Quantises 0..1 into bands, spreading them so the darkest and brightest bands are both used.
            half Posterize(half value, half steps)
            {
                half lastBand = max(steps - 1.0h, 1.0h);
                return min(floor(value * steps), steps - 1.0h) / lastBand;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                half3 normalWS = normalize(input.normalWS);
                Light mainLight = GetMainLight(TransformWorldToShadowCoord(input.positionWS),
                    input.positionWS, half4(1, 1, 1, 1));

                // Half-lambert keeps the dark side from collapsing to one flat band.
                half facing = dot(normalWS, mainLight.direction) * 0.5h + 0.5h;
                half lit = facing * mainLight.shadowAttenuation * mainLight.distanceAttenuation;
                half band = _ShadowSteps <= 1.0h ? step(0.5h, lit) : Posterize(lit, _ShadowSteps);

                // Shadows run cool near the base and warm towards the sunlit top.
                half3 shadowColor = lerp(_CoolShadowColor.rgb, _WarmShadowColor.rgb, input.height);
                half3 albedo = lerp(shadowColor, _HighlightTint.rgb, band);

                // Only half of the sun's hue tints the bands. Its intensity would push every band to white
                // and erase the steps, so the palette alone decides how bright each band is.
                half3 sunHue = mainLight.color / max(max(mainLight.color.r, mainLight.color.g),
                    max(mainLight.color.b, 0.001h));
                half3 color = albedo * lerp(half3(1, 1, 1), sunHue, 0.5h);

                half3 viewDirectionWS = GetWorldSpaceNormalizeViewDir(input.positionWS);
                half rim = pow(1.0h - saturate(dot(normalWS, viewDirectionWS)), _RimPower);

                // A hard-edged rim reads as ink-and-paint, and the sun side keeps it from glowing in shade.
                color += _RimColor.rgb * (step(0.5h, rim) * saturate(facing + 0.25h));

                color = MixFog(color, InitializeInputDataFog(float4(input.positionWS, 1.0), 0.0));
                return half4(color, 1.0h);
            }
            ENDHLSL
        }

        Pass
        {
            Name "ShadowCaster"
            Tags { "LightMode" = "ShadowCaster" }

            ZWrite On
            ZTest LEqual
            ColorMask 0

            HLSLPROGRAM
            #pragma vertex ShadowCasterVert
            #pragma fragment ShadowCasterFrag

            #pragma multi_compile_vertex _ _CASTING_PUNCTUAL_LIGHT_SHADOW

            #include "CloudShadowDepthPasses.hlsl"
            ENDHLSL
        }

        Pass
        {
            Name "DepthOnly"
            Tags { "LightMode" = "DepthOnly" }

            ZWrite On
            ColorMask R

            HLSLPROGRAM
            #pragma vertex DepthOnlyVert
            #pragma fragment DepthOnlyFrag

            #include "CloudShadowDepthPasses.hlsl"
            ENDHLSL
        }

        // Feeds the camera normals texture, which the renderer's SSAO reads.
        Pass
        {
            Name "DepthNormals"
            Tags { "LightMode" = "DepthNormals" }

            ZWrite On

            HLSLPROGRAM
            #pragma vertex DepthNormalsVert
            #pragma fragment DepthNormalsFrag

            #include "CloudShadowDepthPasses.hlsl"
            ENDHLSL
        }
    }
}
