using System.IO;
using ALS.Feedback;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace ALS.Editor
{
    public static class DeathVariantBuilder
    {
        private const string SourceFolder = "Assets/Models/Weapons_v2/DeathVariants/";
        private const string OutputFolder = "Assets/Prefabs/VFX/DeathVariants/";
        private const string FeedbackAssetPath = "Assets/Data/Feedback/Feedback.asset";
        private const string DecalShaderName = "Universal Render Pipeline/Unlit";
        private const string PuddleMaterialPath = OutputFolder + "AcidPuddle.mat";
        private const string PuddleSourceMaterialName = "Glow_Green";

        private static readonly string[] _variantNames =
        {
            "AcidPuddle",
            "AshHusk",
            "FrostDecal",
            "IceShards",
            "ScorchDecal",
        };

        [MenuItem("ALS/VFX/Build Death Variant Prefabs")]
        public static void BuildPrefabs()
        {
            Directory.CreateDirectory(OutputFolder);
            for (var index = 0; index < _variantNames.Length; index++)
            {
                BuildVariant(_variantNames[index]);
            }

            WireFeedbackData();
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
        }

        [MenuItem("ALS/VFX/Wire Death Variants To Feedback")]
        public static void WireFeedbackData()
        {
            var data = AssetDatabase.LoadAssetAtPath<FeedbackData>(FeedbackAssetPath);
            if (data == null)
            {
                return;
            }

            UiFactory.Wire(data, "_scorchDecalPrefab", LoadPrefab("ScorchDecal"));
            UiFactory.Wire(data, "_frostDecalPrefab", LoadPrefab("FrostDecal"));
            UiFactory.Wire(data, "_acidPuddlePrefab", LoadPrefab("AcidPuddle"));
            UiFactory.Wire(data, "_ashHuskPrefab", LoadPrefab("AshHusk"));
            UiFactory.Wire(data, "_iceShardsPrefab", LoadPrefab("IceShards"));
            EditorUtility.SetDirty(data);
            AssetDatabase.SaveAssets();
        }

        private static GameObject LoadPrefab(string variantName)
        {
            return AssetDatabase.LoadAssetAtPath<GameObject>(OutputFolder + variantName + ".prefab");
        }

        private static void BuildVariant(string variantName)
        {
            var source = AssetDatabase.LoadAssetAtPath<GameObject>(SourceFolder + variantName + ".fbx");
            if (source == null)
            {
                return;
            }

            var instance = Object.Instantiate(source);
            instance.name = variantName;
            StripComponents<Collider>(instance);
            StripComponents<Camera>(instance);
            StripComponents<Light>(instance);
            ApplyDecalMaterial(instance, variantName);
            ApplyPuddleMaterial(instance);
            PrefabUtility.SaveAsPrefabAsset(instance, OutputFolder + variantName + ".prefab");
            Object.DestroyImmediate(instance);
        }

        private static void StripComponents<TComponent>(GameObject root)
            where TComponent : Component
        {
            var components = root.GetComponentsInChildren<TComponent>(true);
            for (var index = 0; index < components.Length; index++)
            {
                Object.DestroyImmediate(components[index]);
            }
        }

        private static void ApplyDecalMaterial(GameObject root, string variantName)
        {
            var textureName = DecalTextureName(variantName);
            if (textureName == null)
            {
                return;
            }

            var texture = AssetDatabase.LoadAssetAtPath<Texture2D>(SourceFolder + textureName);
            if (texture == null)
            {
                return;
            }

            var material = EnsureDecalMaterial(variantName, texture);
            var renderers = root.GetComponentsInChildren<MeshRenderer>(true);
            for (var index = 0; index < renderers.Length; index++)
            {
                renderers[index].sharedMaterial = material;
                renderers[index].shadowCastingMode = ShadowCastingMode.Off;
            }
        }

        private static void ApplyPuddleMaterial(GameObject root)
        {
            var material = AssetDatabase.LoadAssetAtPath<Material>(PuddleMaterialPath);
            var renderers = root.GetComponentsInChildren<MeshRenderer>(true);
            for (var index = 0; index < renderers.Length; index++)
            {
                if (renderers[index].sharedMaterial.name == PuddleSourceMaterialName)
                {
                    renderers[index].sharedMaterial = material;
                }
            }
        }

        private static string DecalTextureName(string variantName)
        {
            return variantName switch
            {
                "ScorchDecal" => "Scorch.png",
                "FrostDecal" => "Frost.png",
                _ => null,
            };
        }

        private static Material EnsureDecalMaterial(string variantName, Texture2D texture)
        {
            var path = OutputFolder + variantName + ".mat";
            var shader = Shader.Find(DecalShaderName);
            var material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material == null)
            {
                material = new Material(shader);
                AssetDatabase.CreateAsset(material, path);
            }
            else if (material.shader != shader)
            {
                material.shader = shader;
            }

            ConfigureTransparentMaterial(material, texture);
            EditorUtility.SetDirty(material);
            return material;
        }

        private static void ConfigureTransparentMaterial(Material material, Texture2D texture)
        {
            material.SetTexture("_BaseMap", texture);
            material.SetColor("_BaseColor", Color.white);
            material.SetFloat("_Surface", 1f);
            material.SetFloat("_Blend", 0f);
            material.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
            material.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha);
            material.SetFloat("_SrcBlendAlpha", (float)BlendMode.One);
            material.SetFloat("_DstBlendAlpha", (float)BlendMode.OneMinusSrcAlpha);
            material.SetFloat("_ZWrite", 0f);
            material.SetFloat("_Cull", (float)CullMode.Off);
            material.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            material.SetOverrideTag("RenderType", "Transparent");
            material.SetShaderPassEnabled("ShadowCaster", false);
            material.renderQueue = (int)RenderQueue.Transparent;
        }
    }
}
