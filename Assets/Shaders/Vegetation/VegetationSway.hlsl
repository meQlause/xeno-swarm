#ifndef ALS_VEGETATION_SWAY_INCLUDED
#define ALS_VEGETATION_SWAY_INCLUDED

float4 _AlsWind;
float4 _AlsFocus;
float4 _AlsFade;

float3 ApplySway(float3 positionOS)
{
    float3 positionWS = TransformObjectToWorld(positionOS);
    float bend = positionOS.y * positionOS.y * _Parallax;
    float phase = dot(positionWS.xz, float2(0.31, 0.23));
    float time = _Time.y * _AlsWind.w;
    float wave = sin(time + phase) * 0.5 + sin(time * 2.3 + phase * 1.7) * 0.25 + 0.6;
    float2 offset = _AlsWind.xy * wave * bend;
    positionWS.xz += offset;
    positionWS.y -= dot(offset, offset) * 0.5;
    return TransformWorldToObject(positionWS);
}

half3 InstanceTint(float2 instanceOriginXZ)
{
    float hash = frac(sin(dot(instanceOriginXZ, float2(12.9898, 78.233))) * 43758.5453);
    half3 shift = half3(hash, frac(hash * 7.7), frac(hash * 3.3)) - 0.5;
    return 1 + shift * _TintVariation * 2;
}

half FoliageFadeClipValue(float3 positionWS, float2 pixel)
{
    float3 toFocus = _AlsFocus.xyz - _WorldSpaceCameraPos;
    float lineLength = length(toFocus);
    float3 direction = toFocus / max(lineLength, 0.001);
    float3 toPixel = positionWS - _WorldSpaceCameraPos;
    float along = dot(toPixel, direction);
    float across = length(toPixel - direction * along);
    float onLine = step(0.0, along) * step(along, lineLength);
    float high = smoothstep(_AlsFade.x, _AlsFade.x + 1.0, positionWS.y - _AlsFocus.y);
    float inside = 1.0 - smoothstep(_AlsFocus.w * 0.4, _AlsFocus.w, across);
    return InterleavedGradientNoise(pixel, 0) - _AlsFade.y * inside * high * onLine;
}

#endif
