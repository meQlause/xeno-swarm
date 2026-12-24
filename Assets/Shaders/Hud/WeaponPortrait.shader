Shader "ALS/WeaponPortrait"
{
    Properties
    {
        _BaseColor ("Base Color", Color) = (1, 1, 1, 1)
        [HDR] _EmissionColor ("Emission", Color) = (0, 0, 0, 1)
        _Metallic ("Metallic", Range(0, 1)) = 0
    }

    SubShader
    {
        Tags
        {
            "Queue" = "Geometry"
            "RenderType" = "Opaque"
        }

        Pass
        {
            Cull Off
            ZWrite On
            ZTest LEqual

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma target 3.0
            #include "UnityCG.cginc"
            #include "WeaponPortraitMath.hlsl"

            struct Attributes
            {
                float4 vertex : POSITION;
                float3 normal : NORMAL;
            };

            struct Varyings
            {
                float4 vertex : SV_POSITION;
                float3 normal : TEXCOORD0;
                float3 place : TEXCOORD1;
            };

            float4 _BaseColor;
            float4 _EmissionColor;
            float _Metallic;
            float4 _PortraitRim;
            float4 _PortraitEye;

            Varyings Vert(Attributes input)
            {
                Varyings output;
                float4 place = mul(unity_ObjectToWorld, input.vertex);
                output.place = place.xyz;
                output.normal = mul((float3x3)unity_ObjectToWorld, input.normal);
                output.vertex = mul(UNITY_MATRIX_VP, place);
                return output;
            }

            float4 Frag(Varyings input) : SV_Target
            {
                float3 toEye = normalize(_PortraitEye.xyz - input.place);
                float3 normal = normalize(input.normal);
                normal *= dot(normal, toEye) < 0.0 ? -1.0 : 1.0;
                float3 lit = ShadeWeapon(
                    _BaseColor.rgb, _EmissionColor.rgb, _Metallic, normal, toEye, _PortraitRim.rgb);
                return float4(lit, 1.0);
            }
            ENDHLSL
        }
    }
}
