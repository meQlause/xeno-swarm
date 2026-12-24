using System.Collections.Generic;
using System.Linq;
using ALS.Editor.Streaming;
using ALS.Streaming;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace ALS.Editor.Campaign
{
    internal static class CampaignAreas
    {
        internal static void Create(Scene scene, Terrain terrain, CampaignSceneData plan)
        {
            var paths = new List<string>();
            var areas = new List<StreamingArea>();
            var models = new Dictionary<string, GameObject>();
            foreach (var area in plan.Areas)
            {
                var name = $"{plan.Scene}_{area.AreaId}";
                var path = $"{plan.Folder}/{name}.unity";
                CreateArea(terrain, area, path, models);
                var record = new StreamingArea(area.AreaId, name, area.Bounds);
                var checkpoints = plan.Markers.Where(marker =>
                    marker.Kind == "checkpoint" && marker.Area == area.AreaId
                );
                record.Assign(null, checkpoints.Select(marker => marker.MarkerId).ToArray());
                paths.Add(path);
                areas.Add(record);
            }

            var layout = CampaignSerialized.LoadOrCreate<ChapterLayout>($"{plan.DataFolder}/Layout.asset");
            layout.SetAreas(areas);
            EditorUtility.SetDirty(layout);
            BuildSettingsRegistrar.Add(paths);
            StreamingSceneSetup.Apply(scene, layout, new List<string>());
        }

        private static void CreateArea(
            Terrain terrain,
            CampaignAreaData area,
            string path,
            Dictionary<string, GameObject> models
        )
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Additive);
            var root = new GameObject($"{area.AreaId} Â· {area.Label}");
            SceneManager.MoveGameObjectToScene(root, scene);
            foreach (var prop in area.Props)
            {
                if (!models.TryGetValue(prop.Asset, out var asset))
                {
                    asset = AssetDatabase.LoadAssetAtPath<GameObject>(prop.Asset);
                    models.Add(prop.Asset, asset);
                }

                Place(terrain, root.transform, prop, asset);
            }

            EditorSceneManager.SaveScene(scene, path);
            EditorSceneManager.CloseScene(scene, true);
        }

        private static void Place(Terrain terrain, Transform root, CampaignProp prop, GameObject asset)
        {
            if (asset == null)
            {
                return;
            }

            var instance = (GameObject)PrefabUtility.InstantiatePrefab(asset, root);
            instance.transform.SetPositionAndRotation(
                CampaignTerrain.Ground(terrain, prop.Position),
                Quaternion.Euler(0f, prop.Yaw, 0f) * asset.transform.rotation
            );
            instance.transform.localScale = Vector3.one * prop.Scale;
            GameObjectUtility.SetStaticEditorFlags(instance, StaticEditorFlags.BatchingStatic);
        }
    }
}
