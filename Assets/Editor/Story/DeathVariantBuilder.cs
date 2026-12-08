using System.IO;
using UnityEditor;
using UnityEngine;

namespace ALS.Editor
{
    public static class DeathVariantBuilder
    {
        private const string SourceFolder = "Assets/Models/Weapons_v2/DeathVariants/";
        private const string OutputFolder = "Assets/Prefabs/VFX/DeathVariants/";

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

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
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
