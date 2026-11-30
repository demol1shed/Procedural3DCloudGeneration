// Skybox with the day-to-sunset gradient and sun computed per pixel, so neither is limited by a texture
// resolution. _SunDir must match the scene's directional light.
Shader "ProceduralClouds/SunsetSky"
{
    Properties
    {
        _Blend ("Day to sunset", Range(0, 1)) = 1
        _SunDir ("Direction to the sun", Vector) = (0, 0.15, 1, 0)
    }
    SubShader
    {
        Tags { "Queue" = "Background" "RenderType" = "Background" "PreviewType" = "Skybox" }
        Cull Off
        ZWrite Off

        Pass
        {
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Color.hlsl"

            float _Blend;
            float4 _SunDir;

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 direction : TEXCOORD0;
            };

            Varyings Vert(float4 positionOS : POSITION)
            {
                Varyings output;
                output.positionCS = TransformObjectToHClip(positionOS.xyz);
                output.direction = positionOS.xyz;
                return output;
            }

            // Colour stops by elevation (the y of the view direction), authored in sRGB.
            static const float Stops[7] = { -1.0, -0.03, 0.0, 0.07, 0.18, 0.38, 1.0 };
            static const float3 Day[7] =
            {
                float3(0.50, 0.55, 0.62), float3(0.72, 0.80, 0.88), float3(0.80, 0.89, 0.96),
                float3(0.70, 0.84, 0.96), float3(0.55, 0.74, 0.95), float3(0.38, 0.60, 0.88),
                float3(0.20, 0.40, 0.70)
            };
            static const float3 Evening[7] =
            {
                float3(0.35, 0.22, 0.30), float3(0.85, 0.48, 0.45), float3(1.00, 0.62, 0.38),
                float3(0.98, 0.55, 0.45), float3(0.80, 0.45, 0.62), float3(0.42, 0.34, 0.66),
                float3(0.12, 0.14, 0.36)
            };

            half4 Frag(Varyings input) : SV_Target
            {
                float3 direction = normalize(input.direction);

                int i = 0;
                for (int stop = 1; stop < 6; stop++)
                {
                    if (direction.y > Stops[stop])
                    {
                        i = stop;
                    }
                }

                float t = saturate((direction.y - Stops[i]) / (Stops[i + 1] - Stops[i]));
                float3 color = SRGBToLinear(lerp(lerp(Day[i], Day[i + 1], t), lerp(Evening[i], Evening[i + 1], t), _Blend));

                float facing = saturate(dot(direction, normalize(_SunDir.xyz)));
                float glow = _Blend * (pow(facing, 24.0) * 0.6 + pow(facing, 300.0) * 0.7);
                color += SRGBToLinear(float3(1.0, 0.55, 0.22)) * glow;

                // Anti-aliased sun disk: fades in between 2.3 and 1.9 degrees off the sun direction.
                float disk = smoothstep(2.3, 1.9, degrees(acos(min(facing, 1.0))));
                float3 diskColor = lerp(float3(8.0, 7.5, 6.5), float3(8.0, 5.0, 2.6), _Blend);
                return half4(lerp(color, diskColor, disk), 1.0);
            }
            ENDHLSL
        }
    }
}
