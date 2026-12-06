// Opaque vertex-colour clouds lit by the main light and the ambient probe only.
Shader "ProceduralClouds/LowPolyCloud"
{
    Properties
    {
        _Wrap ("Light Wrap", Range(0, 1)) = 0.5
        _AmbientStrength ("Ambient Strength", Range(0, 2)) = 1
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
            half _Wrap;
            half _AmbientStrength;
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
            #pragma multi_compile_fragment _ _SCREEN_SPACE_OCCLUSION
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
                half3 color : COLOR;
            };

            Varyings Vert(Attributes input)
            {
                Varyings output;
                output.positionWS = TransformObjectToWorld(input.positionOS.xyz);
                output.positionCS = TransformWorldToHClip(output.positionWS);
                output.normalWS = TransformObjectToWorldNormal(input.normalOS);
                output.color = input.color.rgb;

                // Vertex colours arrive as authored (sRGB); Unity converts only material colours.
                #ifndef UNITY_COLORSPACE_GAMMA
                    output.color = SRGBToLinear(output.color);
                #endif
                return output;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                half3 normalWS = normalize(input.normalWS);
                Light mainLight = GetMainLight(TransformWorldToShadowCoord(input.positionWS),
                    input.positionWS, half4(1, 1, 1, 1));
                AmbientOcclusionFactor occlusion =
                    GetScreenSpaceAmbientOcclusion(GetNormalizedScreenSpaceUV(input.positionCS));

                // Wrapping lets light bleed past the terminator, which reads as soft cloud scattering.
                half wrapped = saturate((dot(normalWS, mainLight.direction) + _Wrap) / (1.0h + _Wrap));
                half3 direct = mainLight.color * (wrapped * mainLight.shadowAttenuation *
                    mainLight.distanceAttenuation * occlusion.directAmbientOcclusion);
                half3 ambient = SampleSHPixel(half3(0, 0, 0), normalWS) *
                    (_AmbientStrength * occlusion.indirectAmbientOcclusion);

                half3 color = input.color * (ambient + direct);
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
