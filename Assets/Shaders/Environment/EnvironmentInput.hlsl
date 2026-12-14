#ifndef ALS_ENVIRONMENT_INPUT_INCLUDED
#define ALS_ENVIRONMENT_INPUT_INCLUDED

#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/SurfaceInput.hlsl"

TEXTURE2D(_GrungeMap);
SAMPLER(sampler_GrungeMap);

CBUFFER_START(UnityPerMaterial)
    float4 _BaseMap_ST;
    half4 _BaseColor;
    half4 _EmissionColor;
    half4 _DustColor;
    half4 _RootColor;
    half _RootHeight;
    half _RootStrength;
    half _Cutoff;
    half _BumpScale;
    half _Smoothness;
    half _Metallic;
    half _Parallax;
    half _TintVariation;
    half _FoliageFade;
    half _GrungeScale;
    half _GrungeStrength;
    half _GrimeHeight;
    half _GrimeStrength;
    half _DustAmount;
    UNITY_TEXTURE_STREAMING_DEBUG_VARS;
CBUFFER_END

#endif
