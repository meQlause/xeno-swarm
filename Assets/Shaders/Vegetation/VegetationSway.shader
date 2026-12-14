Shader "ALS/Vegetation Sway"
{
    Properties
    {
        [MainTexture] _BaseMap("Base Map", 2D) = "white" {}
        [MainColor] _BaseColor("Color", Color) = (1, 1, 1, 1)
        [Normal] _BumpMap("Normal Map", 2D) = "bump" {}
        _BumpScale("Normal Scale", Range(0, 2)) = 0.8
        _Cutoff("Cutoff", Range(0, 1)) = 0.5
        _Smoothness("Smoothness", Range(0, 1)) = 0.1
        _Metallic("Metallic", Range(0, 1)) = 0
        [HDR] _EmissionColor("Emission", Color) = (0, 0, 0)
        _GrungeMap("Grunge Noise", 2D) = "gray" {}
        _GrungeScale("Grunge Scale (per metre)", Range(0.02, 1)) = 0.18
        _GrungeStrength("Grunge Strength", Range(0, 1.5)) = 0.7
        _GrimeHeight("Grime Height (m)", Range(0.1, 4)) = 1.2
        _GrimeStrength("Grime Strength", Range(0, 1)) = 0.45
        _DustColor("Dust Colour", Color) = (0.62, 0.52, 0.48, 1)
        _DustAmount("Dust Amount", Range(0, 1)) = 0.35
        _TintVariation("Per-instance tint variation", Range(0, 0.6)) = 0
        _FoliageFade("Fade when covering the player (0/1)", Range(0, 1)) = 0
        _RootColor("Root blend colour (terrain)", Color) = (0.1, 0.13, 0.07, 1)
        _RootHeight("Root blend height (m)", Range(0.05, 1)) = 0.3
        _RootStrength("Root blend strength", Range(0, 1)) = 0
        _Parallax("Sway (metres per square metre of height)", Range(0, 1)) = 0.2
        [Enum(UnityEngine.Rendering.CullMode)] _Cull("Cull", Float) = 2
    }

    SubShader
    {
        Tags
        {
            "RenderType" = "Opaque"
            "RenderPipeline" = "UniversalPipeline"
            "UniversalMaterialType" = "Lit"
            "Queue" = "Geometry"
        }
        LOD 300

        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode" = "UniversalForward" }
            Cull [_Cull]

            HLSLPROGRAM
            #pragma target 2.0
            #pragma vertex EnvironmentVertex
            #pragma fragment EnvironmentFragment
            #pragma shader_feature_local _NORMALMAP
            #pragma shader_feature_local_fragment _SPECULARHIGHLIGHTS_OFF
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile _ _ADDITIONAL_LIGHTS_VERTEX _ADDITIONAL_LIGHTS
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHT_SHADOWS
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
            #pragma multi_compile_fragment _ _LIGHT_COOKIES
            #pragma multi_compile _ _CLUSTER_LIGHT_LOOP
            #include_with_pragmas "Packages/com.unity.render-pipelines.core/ShaderLibrary/FoveatedRenderingKeywords.hlsl"
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Fog.hlsl"
            #pragma multi_compile_instancing
            #define ALS_SWAY
            #include "../Environment/EnvironmentForward.hlsl"
            ENDHLSL
        }

        Pass
        {
            Name "ShadowCaster"
            Tags { "LightMode" = "ShadowCaster" }
            ZWrite On
            ZTest LEqual
            ColorMask 0
            Cull [_Cull]

            HLSLPROGRAM
            #pragma target 2.0
            #pragma vertex SwayShadowVertex
            #pragma fragment ShadowPassFragment
            #pragma multi_compile_instancing
            #pragma multi_compile_vertex _ _CASTING_PUNCTUAL_LIGHT_SHADOW

            #include "../Environment/EnvironmentInput.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/Shaders/ShadowCasterPass.hlsl"
            #include "VegetationSway.hlsl"

            struct SwayShadowAttributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
                float2 texcoord : TEXCOORD0;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            Varyings SwayShadowVertex(SwayShadowAttributes swayInput)
            {
                Attributes input = (Attributes)0;
                input.positionOS = float4(ApplySway(swayInput.positionOS.xyz), 1);
                input.normalOS = swayInput.normalOS;
                input.texcoord = swayInput.texcoord;
                UNITY_TRANSFER_INSTANCE_ID(swayInput, input);
                return ShadowPassVertex(input);
            }
            ENDHLSL
        }

        Pass
        {
            Name "DepthOnly"
            Tags { "LightMode" = "DepthOnly" }
            ZWrite On
            ColorMask R
            Cull [_Cull]

            HLSLPROGRAM
            #pragma target 2.0
            #pragma vertex SwayDepthVertex
            #pragma fragment DepthOnlyFragment
            #pragma multi_compile_instancing

            #include "../Environment/EnvironmentInput.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/Shaders/DepthOnlyPass.hlsl"
            #include "VegetationSway.hlsl"

            struct SwayDepthAttributes
            {
                float4 position : POSITION;
                float2 texcoord : TEXCOORD0;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            Varyings SwayDepthVertex(SwayDepthAttributes swayInput)
            {
                Attributes input = (Attributes)0;
                input.position = float4(ApplySway(swayInput.position.xyz), 1);
                input.texcoord = swayInput.texcoord;
                UNITY_TRANSFER_INSTANCE_ID(swayInput, input);
                return DepthOnlyVertex(input);
            }
            ENDHLSL
        }
    }
}
