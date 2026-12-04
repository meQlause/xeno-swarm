Shader "ALS/Dusk Sky"
{
    Properties
    {
        _Zenith("Zenith", Color) = (0.05, 0.05, 0.16, 1)
        _Mid("Mid", Color) = (0.28, 0.16, 0.38, 1)
        _Horizon("Horizon", Color) = (0.85, 0.42, 0.33, 1)
        _Ground("Below Horizon", Color) = (0.16, 0.12, 0.2, 1)
        _CloudColor("Cloud", Color) = (0.55, 0.3, 0.42, 1)
        _CloudAmount("Cloud Amount", Range(0, 1)) = 0.55
        _MoonDirection("Moon Direction", Vector) = (-0.35, 0.42, 0.83, 0)
        _MoonColor("Moon", Color) = (0.86, 0.9, 0.98, 1)
        _MoonSize("Moon Size", Range(0.01, 0.4)) = 0.11
        _StarAmount("Stars", Range(0, 1)) = 0.5
    }

    SubShader
    {
        Tags { "Queue" = "Background" "RenderType" = "Background" "PreviewType" = "Skybox" }
        Cull Off
        ZWrite Off

        Pass
        {
            CGPROGRAM
            #pragma vertex Vertex
            #pragma fragment Fragment
            #pragma target 2.0
            #include "UnityCG.cginc"

            half4 _Zenith, _Mid, _Horizon, _Ground, _CloudColor, _MoonColor;
            half _CloudAmount, _MoonSize, _StarAmount;
            float4 _MoonDirection;

            struct Varyings
            {
                float4 position : SV_POSITION;
                float3 direction : TEXCOORD0;
            };

            Varyings Vertex(float4 positionOS : POSITION)
            {
                Varyings output;
                output.position = UnityObjectToClipPos(positionOS);
                output.direction = positionOS.xyz;
                return output;
            }

            float Hash(float2 cell)
            {
                return frac(sin(dot(cell, float2(127.1, 311.7))) * 43758.5453);
            }

            float ValueNoise(float2 point2)
            {
                float2 cell = floor(point2);
                float2 local = frac(point2);
                local = local * local * (3 - 2 * local);
                return lerp(lerp(Hash(cell), Hash(cell + float2(1, 0)), local.x), lerp(Hash(cell + float2(0, 1)), Hash(cell + 1), local.x), local.y);
            }

            half4 Fragment(Varyings input) : SV_Target
            {
                float3 dir = normalize(input.direction);
                float height = dir.y;
                half3 color = lerp(_Horizon.rgb, _Mid.rgb, smoothstep(0.0, 0.22, height));
                color = lerp(color, _Zenith.rgb, smoothstep(0.18, 0.75, height));
                color = lerp(color, _Ground.rgb, smoothstep(0.0, -0.12, height));
                float2 plane = dir.xz / (abs(height) + 0.22);
                float bands = ValueNoise(plane * float2(1.4, 5.0) + 3.1) * 0.65 + ValueNoise(plane * float2(3.8, 11.0)) * 0.35;
                float cloud = smoothstep(1.0 - _CloudAmount, 1.0 - _CloudAmount + 0.22, bands) * smoothstep(0.0, 0.1, height) * smoothstep(0.85, 0.35, height);
                color = lerp(color, _CloudColor.rgb * (0.7 + 0.5 * smoothstep(0.0, 0.3, height)), cloud * 0.75);
                float3 moonDir = normalize(_MoonDirection.xyz);
                float moonDot = dot(dir, moonDir);
                float disc = smoothstep(cos(_MoonSize), cos(_MoonSize * 0.93), moonDot);
                float craters = 0.82 + 0.18 * ValueNoise(dir.xy * 90 + dir.z * 40);
                color += _MoonColor.rgb * (disc * craters * (1 - cloud * 0.6) + pow(saturate(moonDot), 48) * 0.25);
                float2 starCell = floor((dir.xz / (abs(height) + 0.3)) * 160 + dir.y * 40);
                float star = step(1.0 - 0.012 * _StarAmount, Hash(starCell)) * smoothstep(0.12, 0.45, height) * (1 - cloud);
                color += star * 0.9;
                return half4(color, 1);
            }
            ENDCG
        }
    }
}
