using System.IO;
using ALS.Feedback;
using UnityEditor;
using UnityEngine;

namespace ALS.Editor
{
    public static class DeathVariantBuilder
    {
        private const string SourceFolder = "Assets/Models/Weapons_v2/DeathVariants/";
        private const string OutputFolder = "Assets/Prefabs/VFX/DeathVariants/";
        private const string FeedbackAssetPath = "Assets/Data/Feedback/Feedback.asset";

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
            PrefabUtility.SaveAsPrefabAsset(instance, OutputFolder + variantName + ".prefab");
            Object.DestroyImmediate(instance);
        }
    }
}
