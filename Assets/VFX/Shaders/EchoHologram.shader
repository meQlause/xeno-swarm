Shader "ALS/EchoHologram"
{
    Properties
    {
        _Color ("Color", Color) = (0.15, 0.95, 0.9, 1)
        _Fade ("Fade", Range(0, 1)) = 1
        _FresnelPower ("Fresnel Power", Float) = 2.5
        _ScanDensity ("Scanline Density", Float) = 70
        _ScanSpeed ("Scanline Speed", Float) = 1.6
        _Flicker ("Flicker", Range(0, 1)) = 0.3
        _Jitter ("Vertical Jitter", Float) = 0.02
        _RimColor ("Rim Color", Color) = (0.75, 1, 1, 1)
        _CoreColor ("Core Color", Color) = (0.01, 0.1, 0.13, 1)
        _BaseY ("Sweep Base Height", Float) = 0
        _SweepHeight ("Sweep Height", Float) = 2.2
        _Sweep ("Sweep Progress", Range(0, 1)) = 1
        [Toggle] _IsRing ("Is Ground Ring", Float) = 0
    }

    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent" "RenderPipeline" = "UniversalPipeline" }

        Pass
        {
            Name "Hologram"
            Tags { "LightMode" = "UniversalForward" }
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            Cull Off

            HLSLPROGRAM
            #pragma vertex Vertex
            #pragma fragment Fragment
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _Color;
                half _Fade;
                half _FresnelPower;
                half _ScanDensity;
                half _ScanSpeed;
                half _Flicker;
                half _Jitter;
                half _IsRing;
                half4 _RimColor;
                half4 _CoreColor;
                half _BaseY;
                half _SweepHeight;
                half _Sweep;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
                float2 uv : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                float3 normalWS : TEXCOORD1;
                float2 uv : TEXCOORD2;
            };

            float Hash(float value)
            {
                return frac(sin(value * 91.345) * 43758.5453);
            }

            Varyings Vertex(Attributes input)
            {
                Varyings output;
                float3 positionWS = TransformObjectToWorld(input.positionOS.xyz);
                float tick = floor(_Time.y * 22.0);
                positionWS.y += (Hash(tick) - 0.5) * _Jitter * step(0.6, Hash(tick + 7.0)) * (1.0 - _IsRing);
                output.positionWS = positionWS;
                output.positionCS = TransformWorldToHClip(positionWS);
                output.normalWS = TransformObjectToWorldNormal(input.normalOS);
                output.uv = input.uv;
                return output;
            }

            half4 Fragment(Varyings input) : SV_Target
            {
                float flicker = 1.0 - _Flicker * step(0.86, Hash(floor(_Time.y * 18.0)));
                float radius = length(input.uv - 0.5) * 2.0;
                float ring = (1.0 - smoothstep(0.0, 0.14, abs(radius - 0.82))) + 0.18 * (1.0 - smoothstep(0.0, 0.82, radius));
                float sweep = 0.75 + 0.25 * sin(radius * 14.0 - _Time.y * 3.0);
                float ringAlpha = ring * sweep * step(radius, 1.0);

                float3 viewDir = normalize(GetWorldSpaceViewDir(input.positionWS));
                float fresnel = pow(1.0 - saturate(abs(dot(normalize(input.normalWS), viewDir))), _FresnelPower);
                float rim = saturate(fresnel * 1.6);
                float lineMask = step(0.5, frac(input.positionWS.y * _ScanDensity * 0.1 - _Time.y * _ScanSpeed));
                float scan = 0.45 + 0.55 * lineMask;

                float height = input.positionWS.y - _BaseY;
                float sweepY = _Sweep * _SweepHeight;
                clip(lerp(sweepY - height, 1.0, _IsRing));
                float band = 1.0 - saturate((sweepY - height) / 0.18);
                band *= step(_Sweep, 0.999);

                float3 body = lerp(_CoreColor.rgb, _Color.rgb, lineMask * 0.35);
                float3 colour = lerp(body, _RimColor.rgb, rim) + band * _RimColor.rgb;
                float bodyAlpha = lerp(0.62, 1.0, rim) * scan + band;

                float alpha = lerp(bodyAlpha, ringAlpha, _IsRing) * flicker * _Fade;
                colour = lerp(colour, _Color.rgb * (1.0 + ring), _IsRing);
                return half4(colour, saturate(alpha));
            }
            ENDHLSL
        }
    }
}
