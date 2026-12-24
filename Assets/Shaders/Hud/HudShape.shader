Shader "ALS/HudShape"
{
    Properties
    {
        [PerRendererData] _MainTex ("Picture", 2D) = "white" {}
        _StencilComp ("Stencil Comparison", Float) = 8
        _Stencil ("Stencil ID", Float) = 0
        _StencilOp ("Stencil Operation", Float) = 0
        _StencilWriteMask ("Stencil Write Mask", Float) = 255
        _StencilReadMask ("Stencil Read Mask", Float) = 255
        _ColorMask ("Color Mask", Float) = 15
    }

    SubShader
    {
        Tags
        {
            "Queue" = "Transparent"
            "IgnoreProjector" = "True"
            "RenderType" = "Transparent"
            "PreviewType" = "Plane"
        }

        Stencil
        {
            Ref [_Stencil]
            Comp [_StencilComp]
            Pass [_StencilOp]
            ReadMask [_StencilReadMask]
            WriteMask [_StencilWriteMask]
        }

        Cull Off
        Lighting Off
        ZWrite Off
        ZTest [unity_GUIZTestMode]
        Blend One OneMinusSrcAlpha
        ColorMask [_ColorMask]

        Pass
        {
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma target 3.0
            #pragma shader_feature_local _SHAPE_GLASS _SHAPE_GAUGE _SHAPE_PICTURE _SHAPE_SHADOW
            #include "UnityCG.cginc"
            #include "HudShapeMath.hlsl"

            struct Attributes
            {
                float4 vertex : POSITION;
                float4 color : COLOR;
                float4 place : TEXCOORD0;
                float4 look : TEXCOORD1;
            };

            struct Varyings
            {
                float4 vertex : SV_POSITION;
                float4 color : COLOR;
                float4 place : TEXCOORD0;
                float4 look : TEXCOORD1;
            };

            sampler2D _MainTex;

            Varyings Vert(Attributes input)
            {
                Varyings output;
                output.vertex = UnityObjectToClipPos(input.vertex);
                output.color = input.color;
                output.place = input.place;
                output.look = input.look;
                return output;
            }

            float4 Frag(Varyings input) : SV_Target
            {
                float2 p = input.place.xy;
                float2 halfSize = input.place.zw;
                float4 look = input.look;
                #if defined(_SHAPE_GAUGE)
                float4 color = PaintGauge(p, halfSize, look.x, look.y, input.color.rgb);
                #elif defined(_SHAPE_PICTURE)
                float4 color = PaintPicture(_MainTex, p, halfSize);
                #elif defined(_SHAPE_SHADOW)
                float4 color = PaintShadow(_MainTex, p, halfSize, look.x);
                #else
                float4 color = PaintGlass(p, halfSize, look.x, input.color.rgb, look.y, look.z, look.w);
                #endif
                return color * input.color.a;
            }
            ENDHLSL
        }
    }
}
