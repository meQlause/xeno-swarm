using System;
using ALS.Editor.Campaign;
using ALS.Enemies;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Object = UnityEngine.Object;

namespace ALS.Editor
{
    public static class WaveModeRosterSetup
    {
        private const string CrashSiteScenePath = "Assets/Scenes/CrashSite.unity";
        private const string TitanDataPath = "Assets/Data/Enemies/BroodTitan.asset";

        private static readonly string[] _bossNames =
        {
            "BROOD TITAN",
            "DUNE LEVIATHAN",
            "MYCO MOTHER",
            "HIVE WARDEN",
            "HEART OF THE HIVE",
            "THE REMEMBERER",
        };

        private static readonly string[] _bossModelNames =
        {
            string.Empty,
            "DuneLeviathan",
            "MycoMother",
            "HiveWarden",
            "HeartOfTheHive",
            "TheRememberer",
        };

        private static readonly int[] _bossChapterOverrides = { 0, 4, 3, 5, 8, 7 };

        [MenuItem("ALS/Wave/Wire Wave Mode Monster & Boss Roster")]
        public static void ApplyAll()
        {
            CampaignEnemyAssets.BuildControllers();
            var scene = EditorSceneManager.OpenScene(CrashSiteScenePath, OpenSceneMode.Single);
            var burrows = Object.FindAnyObjectByType<BurrowSpawner>(FindObjectsInactive.Include);
            if (burrows != null)
            {
                CampaignEnemyAssets.Configure(burrows);
            }

            var bosses = Object.FindAnyObjectByType<BossSpawner>(FindObjectsInactive.Include);
            if (bosses != null)
            {
                ConfigureBosses(bosses);
            }

            EditorSceneManager.SaveScene(scene);
            AssetDatabase.SaveAssets();
        }

        private static void ConfigureBosses(BossSpawner bosses)
        {
            var models = new GameObject[_bossModelNames.Length];
            var overrides = new RuntimeAnimatorController[_bossChapterOverrides.Length];
            for (var index = 0; index < _bossModelNames.Length; index++)
            {
                models[index] = LoadBossModel(_bossModelNames[index]);
                overrides[index] = LoadBossOverride(_bossChapterOverrides[index]);
            }

            using var serialized = new SerializedObject(bosses);
            CampaignSerialized.References(serialized, "_waveBossModels", models);
            CampaignSerialized.References(serialized, "_waveBossOverrides", overrides);
            var data = Array.ConvertAll(_bossChapterOverrides, LoadBossData);
            CampaignSerialized.References(serialized, "_waveBossData", data);
            CampaignSerialized.Texts(serialized, "_waveBossNames", _bossNames);
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        private static GameObject LoadBossModel(string modelName)
        {
            if (string.IsNullOrEmpty(modelName))
            {
                return null;
            }

            return AssetDatabase.LoadAssetAtPath<GameObject>($"Assets/Prefabs/Art/{modelName}.prefab")
                ?? AssetDatabase.LoadAssetAtPath<GameObject>($"Assets/Models/{modelName}/{modelName}.fbx");
        }

        private static BossData LoadBossData(int chapter)
        {
            return AssetDatabase.LoadAssetAtPath<BossData>(
                chapter <= 0 ? TitanDataPath : $"Assets/Data/Story/Ch{chapter}/Boss.asset"
            );
        }

        private static RuntimeAnimatorController LoadBossOverride(int chapter)
        {
            if (chapter <= 0)
            {
                return null;
            }

            return AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>(
                $"Assets/Data/Story/Ch{chapter}/Boss.overrideController"
            );
        }
    }
}
