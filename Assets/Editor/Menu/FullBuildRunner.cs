using System;
using System.Collections.Generic;
using System.IO;
using ALS.Game;
using ALS.Weapons;
using UnityEditor;
using UnityEditor.Build.Reporting;

namespace ALS.Editor
{
    public static class FullBuildRunner
    {
        private const string KitPath = "Assets/Prefabs/Progression/StoryKit.prefab";
        private const string CatalogPath = "Assets/Data/Weapons/WeaponCatalog.asset";
        private const string ApkPath = "Builds/AlienLastStand.apk";

        [MenuItem("ALS/Build/Build All Assets")]
        public static void BuildAssets()
        {
            MainMenuSceneBuilder.Build();
            PruneMissingBuildScenes();
            WeaponV2Builder.BuildControllers();
            WeaponAssetBuilder.Build();
            PatchStoryKitWeapons();
            DeathVariantBuilder.BuildPrefabs();
            CritterAndAnimBuilder.BuildAll();
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            CodeAuditRunner.RunAudit();
        }

        [MenuItem("ALS/Build/Build Android APK")]
        public static void BuildAndroidApk()
        {
            PruneMissingBuildScenes();
            Directory.CreateDirectory("Builds");
            var options = new BuildPlayerOptions
            {
                scenes = EnabledScenePaths(),
                locationPathName = ApkPath,
                target = BuildTarget.Android,
                options = BuildOptions.None,
            };
            var report = BuildPipeline.BuildPlayer(options);
            if (report.summary.result != BuildResult.Succeeded)
            {
                throw new InvalidOperationException("Android build failed: " + report.summary.result);
            }
        }

        private static void PatchStoryKitWeapons()
        {
            var catalog = AssetDatabase.LoadAssetAtPath<WeaponCatalog>(CatalogPath);
            var tracks = UpgradeTrackBuilder.Build();
            var dropPrefab = WeaponPrefabBuilder.BuildPickups();
            var feel = HeavyAudioBuilder.Build();
            var root = PrefabUtility.LoadPrefabContents(KitPath);
            var kit = root.GetComponent<StoryKit>();
            UiFactory.Wire(kit, "_catalog", catalog);
            UiFactory.WireAll(kit, "_tracks", tracks);
            UiFactory.Wire(kit, "_dropPrefab", dropPrefab);
            UiFactory.Wire(kit, "_heavyFeel", feel);
            PrefabUtility.SaveAsPrefabAsset(root, KitPath);
            PrefabUtility.UnloadPrefabContents(root);
        }

        private static void PruneMissingBuildScenes()
        {
            var valid = new List<EditorBuildSettingsScene>();
            foreach (var entry in EditorBuildSettings.scenes)
            {
                if (File.Exists(entry.path))
                {
                    valid.Add(entry);
                }
            }

            EditorBuildSettings.scenes = valid.ToArray();
        }

        private static string[] EnabledScenePaths()
        {
            var paths = new List<string>();
            foreach (var entry in EditorBuildSettings.scenes)
            {
                if (entry.enabled && File.Exists(entry.path))
                {
                    paths.Add(entry.path);
                }
            }

            return paths.ToArray();
        }
    }
}
