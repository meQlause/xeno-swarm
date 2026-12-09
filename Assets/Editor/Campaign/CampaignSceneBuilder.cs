using System;
using System.IO;
using System.Linq;
using ALS.Atmosphere;
using ALS.Editor.Streaming;
using ALS.Enemies;
using ALS.Game;
using ALS.Player;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

namespace ALS.Editor.Campaign
{
    public static class CampaignSceneBuilder
    {
        private const string Template = "Assets/Scenes/Story/Ch1_Wreck.unity";

        [MenuItem("ALS/Campaign/Assemble Chapter 2–8")]
        public static void Run()
        {
            CampaignEnemyAssets.BuildControllers();
            for (var chapter = 2; chapter <= 8; chapter++)
            {
                var path = $"Builds/Campaign/Ch{chapter}.json";
                var plan = JsonUtility.FromJson<CampaignSceneData>(File.ReadAllText(path));
                Create(plan);
            }

            AssetDatabase.SaveAssets();
        }

        private static void Create(CampaignSceneData plan)
        {
            Directory.CreateDirectory(plan.Folder);
            Directory.CreateDirectory(plan.DataFolder);
            AssetDatabase.Refresh();
            var scene = EditorSceneManager.OpenScene(Template, OpenSceneMode.Single);
            var director = FindIn<ChapterDirector>(scene);
            var terrain = FindIn<Terrain>(scene);
            PruneMap(director.transform.parent, director.transform, terrain.transform, plan.Prefix);
            CampaignTerrain.Create(plan, terrain);
            PlacePlayer(scene, terrain, plan.Start);
            CampaignLighting.Configure(plan, FindIn<LightingProfileApplier>(scene));
            CampaignBossAssets.Configure(plan, FindIn<BossSpawner>(scene));
            CampaignEnemyAssets.Configure(FindIn<BurrowSpawner>(scene));
            CampaignGameplay.Configure(director, terrain, plan);
            CampaignFeatureBuilder.Create(director.transform.parent, terrain, plan);
            CampaignAreas.Create(scene, terrain, plan);
            if (!EditorSceneManager.SaveScene(scene, plan.MainScene))
            {
                throw new InvalidOperationException($"Could not save {plan.MainScene}");
            }

            BuildSettingsRegistrar.Add(new[] { plan.MainScene });
            Debug.Log($"{plan.Label}: saved {plan.Areas.Length} additive areas and {plan.Markers.Length} markers.");
        }

        private static TComponent FindIn<TComponent>(Scene scene)
            where TComponent : Component
        {
            return scene
                .GetRootGameObjects()
                .Select(root => root.GetComponentInChildren<TComponent>(true))
                .First(component => component != null);
        }

        private static void PruneMap(Transform root, Transform director, Transform terrain, string prefix)
        {
            root.name = $"{prefix}_Map";
            foreach (var item in root.Cast<Transform>().ToArray())
            {
                if (item != director && item != terrain)
                {
                    Object.DestroyImmediate(item.gameObject);
                }
            }
        }

        private static void PlacePlayer(Scene scene, Terrain terrain, Vector3 start)
        {
            var player = FindIn<PlayerRespawn>(scene).transform;
            var spawn = CampaignTerrain.Ground(terrain, start, 0.25f);
            var displacement = spawn - player.position;
            player.position = spawn;
            foreach (var root in scene.GetRootGameObjects())
            {
                if (root.name is "Main Camera" or "CM_FollowCam")
                {
                    root.transform.position += displacement;
                }
            }
        }
    }
}
