#ifndef PROCEDURAL_CLOUDS_SHADOW_DEPTH_PASSES
#define PROCEDURAL_CLOUDS_SHADOW_DEPTH_PASSES

// Passes every cloud shader shares, as the shapes do not depend on the shading style. The including
// shader declares its UnityPerMaterial buffer first, and each Pass names the functions it wants with
// #pragma vertex and #pragma fragment.

#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Shadows.hlsl"

// Set by URP while it renders shadow maps.
float3 _LightDirection;
float3 _LightPosition;

float4 ShadowCasterVert(float4 positionOS : POSITION, float3 normalOS : NORMAL) : SV_POSITION
{
    float3 positionWS = TransformObjectToWorld(positionOS.xyz);
    float3 normalWS = TransformObjectToWorldNormal(normalOS);

    #if _CASTING_PUNCTUAL_LIGHT_SHADOW
        float3 lightDirectionWS = normalize(_LightPosition - positionWS);
    #else
        float3 lightDirectionWS = _LightDirection;
    #endif

    float4 positionCS = TransformWorldToHClip(ApplyShadowBias(positionWS, normalWS, lightDirectionWS));
    return ApplyShadowClamping(positionCS);
}

half4 ShadowCasterFrag() : SV_Target
{
    return 0;
}

float4 DepthOnlyVert(float4 positionOS : POSITION) : SV_POSITION
{
    return TransformObjectToHClip(positionOS.xyz);
}

half DepthOnlyFrag(float4 positionCS : SV_POSITION) : SV_Target
{
    return positionCS.z;
}

struct DepthNormalsVaryings
{
    float4 positionCS : SV_POSITION;
    half3 normalWS : TEXCOORD0;
};

DepthNormalsVaryings DepthNormalsVert(float4 positionOS : POSITION, float3 normalOS : NORMAL)
{
    DepthNormalsVaryings output;
    output.positionCS = TransformObjectToHClip(positionOS.xyz);
    output.normalWS = TransformObjectToWorldNormal(normalOS);
    return output;
}

// shortcut: unpacked normals suit the forward paths; add _GBUFFER_NORMALS_OCT encoding
// if the renderer switches to Deferred.
half4 DepthNormalsFrag(DepthNormalsVaryings input) : SV_Target
{
    return half4(normalize(input.normalWS), 0.0h);
}

#endif
