#ifndef ALS_VEGETATION_SWAY_INCLUDED
#define ALS_VEGETATION_SWAY_INCLUDED

float4 _AlsWind;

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

#endif
