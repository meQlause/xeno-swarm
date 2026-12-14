#ifndef ALS_ENVIRONMENT_FORWARD_INCLUDED
#define ALS_ENVIRONMENT_FORWARD_INCLUDED

#include "EnvironmentInput.hlsl"
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
#ifdef ALS_SWAY
#include "../Vegetation/VegetationSway.hlsl"
#endif

struct Attributes
{
    float4 positionOS : POSITION;
    float3 normalOS : NORMAL;
    float4 tangentOS : TANGENT;
    float2 texcoord : TEXCOORD0;
    half4 color : COLOR;
    UNITY_VERTEX_INPUT_INSTANCE_ID
};

struct Varyings
{
    float2 uv : TEXCOORD0;
    float3 positionWS : TEXCOORD1;
    half3 normalWS : TEXCOORD2;
    half4 colorHeight : TEXCOORD3;
    half4 tangentWS : TEXCOORD4;
    half4 fogAndVertexLight : TEXCOORD5;
    half3 vertexSH : TEXCOORD6;
    float4 positionCS : SV_POSITION;
    UNITY_VERTEX_INPUT_INSTANCE_ID
};

half GrungeNoise(float3 positionWS, half3 normalWS)
{
    float3 scaled = positionWS * _GrungeScale;
    half3 weights = pow(abs(normalWS), 4);
    weights /= weights.x + weights.y + weights.z;
    half onX = SAMPLE_TEXTURE2D(_GrungeMap, sampler_GrungeMap, scaled.zy).r;
    half onY = SAMPLE_TEXTURE2D(_GrungeMap, sampler_GrungeMap, scaled.xz).r;
    half onZ = SAMPLE_TEXTURE2D(_GrungeMap, sampler_GrungeMap, scaled.xy).r;
    return onX * weights.x + onY * weights.y + onZ * weights.z;
}

Varyings EnvironmentVertex(Attributes input)
{
    Varyings output = (Varyings)0;
    UNITY_SETUP_INSTANCE_ID(input);
    UNITY_TRANSFER_INSTANCE_ID(input, output);
#ifdef ALS_SWAY
    input.positionOS.xyz = ApplySway(input.positionOS.xyz);
#endif
    VertexPositionInputs vertexInput = GetVertexPositionInputs(input.positionOS.xyz);
    VertexNormalInputs normalInput = GetVertexNormalInputs(input.normalOS, input.tangentOS);
    output.uv = TRANSFORM_TEX(input.texcoord, _BaseMap);
    output.positionWS = vertexInput.positionWS;
    output.normalWS = normalInput.normalWS;
    output.tangentWS = half4(normalInput.tangentWS, input.tangentOS.w * GetOddNegativeScale());
    output.positionCS = vertexInput.positionCS;
    output.colorHeight = half4(input.color.rgb, vertexInput.positionWS.y - UNITY_MATRIX_M._m13);
#ifdef ALS_SWAY
    output.colorHeight.rgb *= InstanceTint(float2(UNITY_MATRIX_M._m03, UNITY_MATRIX_M._m23));
#endif
    half3 vertexLight = 0;
#ifdef _ADDITIONAL_LIGHTS_VERTEX
    vertexLight = VertexLighting(vertexInput.positionWS, normalInput.normalWS);
#endif
    output.fogAndVertexLight = half4(ComputeFogFactor(vertexInput.positionCS.z), vertexLight);
    output.vertexSH = SampleSHVertex(output.normalWS);
    return output;
}

half4 EnvironmentFragment(Varyings input) : SV_Target
{
    UNITY_SETUP_INSTANCE_ID(input);
#ifdef ALS_SWAY
    if (_FoliageFade > 0.5)
    {
        clip(FoliageFadeClipValue(input.positionWS, input.positionCS.xy));
    }
#endif
    half3 normalWS = normalize(input.normalWS);
#ifdef _NORMALMAP
    half3 normalTS = SampleNormal(input.uv, TEXTURE2D_ARGS(_BumpMap, sampler_BumpMap), _BumpScale);
    half3 tangentWS = normalize(input.tangentWS.xyz);
    half3 bitangentWS = cross(normalWS, tangentWS) * input.tangentWS.w;
    normalWS = normalize(TransformTangentToWorld(normalTS, half3x3(tangentWS, bitangentWS, normalWS)));
#endif
#ifdef ALS_SWAY
    normalWS = normalize(lerp(normalWS, half3(0, 1, 0), 0.35));
#endif
    half noise = GrungeNoise(input.positionWS, normalWS);
    half3 albedo = SampleAlbedoAlpha(input.uv, TEXTURE2D_ARGS(_BaseMap, sampler_BaseMap)).rgb;
    albedo *= _BaseColor.rgb * input.colorHeight.rgb;
    albedo *= 1 + (noise - 0.5) * _GrungeStrength;
    albedo *= 1 - _GrimeStrength * saturate(1 - input.colorHeight.a / _GrimeHeight) * (0.6 + noise * 0.8);
    half dust = smoothstep(0.5, 0.9, normalWS.y) * saturate(_DustAmount * (0.5 + noise));
    albedo = lerp(albedo, _DustColor.rgb, dust);
#ifdef ALS_SWAY
    half swayHeight = saturate(input.colorHeight.a / max(_RootHeight, 0.25));
    albedo = lerp(albedo, _RootColor.rgb, _RootStrength * (1 - swayHeight));
    albedo *= lerp(0.86, 1.06, swayHeight);
#endif

    InputData inputData = (InputData)0;
    inputData.positionWS = input.positionWS;
    inputData.normalWS = normalWS;
    inputData.viewDirectionWS = GetWorldSpaceNormalizeViewDir(input.positionWS);
    inputData.shadowCoord = TransformWorldToShadowCoord(input.positionWS);
    inputData.fogCoord = InitializeInputDataFog(float4(input.positionWS, 1), input.fogAndVertexLight.x);
    inputData.vertexLighting = input.fogAndVertexLight.yzw;
    inputData.bakedGI = SampleSHPixel(input.vertexSH, normalWS);
    inputData.normalizedScreenSpaceUV = GetNormalizedScreenSpaceUV(input.positionCS);
    inputData.shadowMask = half4(1, 1, 1, 1);

    SurfaceData surfaceData = (SurfaceData)0;
    surfaceData.albedo = albedo;
    surfaceData.metallic = _Metallic;
    surfaceData.smoothness = saturate(_Smoothness * (0.7 + noise * 0.6));
    surfaceData.normalTS = half3(0, 0, 1);
    surfaceData.emission = _EmissionColor.rgb;
    surfaceData.occlusion = 1;
#ifdef ALS_SWAY
    Light mainLight = GetMainLight();
    half backDot = pow(saturate(dot(-mainLight.direction, inputData.viewDirectionWS)), 3.0);
    half wrapLight = saturate(dot(normalWS, mainLight.direction) * 0.5 + 0.5);
    half translucency = (backDot * 0.20 + wrapLight * 0.08) * swayHeight;
    surfaceData.emission += albedo * mainLight.color * translucency;
    surfaceData.occlusion = lerp(0.42, 1.0, swayHeight) * lerp(0.78, 1.0, noise);
#endif
    surfaceData.alpha = 1;
    half4 color = UniversalFragmentPBR(inputData, surfaceData);
    color.rgb = MixFog(color.rgb, inputData.fogCoord);
    return color;
}

#endif
