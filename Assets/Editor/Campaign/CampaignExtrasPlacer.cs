using System.Collections.Generic;
using ALS.Game;
using ALS.Map;
using ALS.Streaming;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

namespace ALS.Editor.Campaign
{
    public static class CampaignExtrasPlacer
    {
        private const string RootName = "B4_Extras";

        [MenuItem("ALS/Campaign/Place Hazards Loot Critters")]
        public static void PlaceAll()
        {
            for (var chapter = 1; chapter <= 8; chapter++)
            {
                PlaceChapter(chapter);
            }

            AssetDatabase.SaveAssets();
        }

        private static void PlaceChapter(int chapter)
        {
            var sceneName = StoryCampaign.SceneForChapter($"ch{chapter}");
            EditorSceneManager.OpenScene($"Assets/Scenes/Story/{sceneName}.unity", OpenSceneMode.Single);
            var streamer = Object.FindAnyObjectByType<ZoneStreamer>(FindObjectsInactive.Include);
            var terrain = Object.FindAnyObjectByType<Terrain>(FindObjectsInactive.Include);
            if (streamer == null || streamer.Layout == null || terrain == null)
            {
                return;
            }

            var finder = CampaignSpotFinder.Create(terrain);
            var plan = CampaignExtrasPlan.ForChapter(chapter);
            for (var index = 0; index < streamer.Layout.Count; index++)
            {
                PlaceArea(finder, new ChapterTarget(chapter, sceneName, streamer.Layout.Area(index), index), plan);
            }
        }

        private static void PlaceArea(
            CampaignSpotFinder finder,
            ChapterTarget target,
            List<CampaignExtrasPlan.Entry> plan
        )
        {
            var areaPath = $"Assets/Scenes/Story/{target.SceneName}/{target.Area.SceneName}.unity";
            var areaScene = EditorSceneManager.OpenScene(areaPath, OpenSceneMode.Additive);
            RemovePrevious(areaScene);
            var root = new GameObject(RootName);
            SceneManager.MoveGameObjectToScene(root, areaScene);
            Physics.SyncTransforms();
            var context = new AreaContext(target, root.transform, new List<Vector3>());
            PlaceCritters(finder, context);
            for (var index = 0; index < plan.Count; index++)
            {
                if (plan[index].AreaIndex == target.AreaIndex)
                {
                    SpawnEntry(finder, context, plan[index], index);
                }
            }

            EditorSceneManager.SaveScene(areaScene);
            EditorSceneManager.CloseScene(areaScene, true);
        }

        private static void RemovePrevious(Scene areaScene)
        {
            foreach (var root in areaScene.GetRootGameObjects())
            {
                if (root.name == RootName)
                {
                    Object.DestroyImmediate(root);
                }
            }
        }

        private static void PlaceCritters(CampaignSpotFinder finder, AreaContext context)
        {
            SpawnEntry(finder, context, CritterEntry("ScavengerCritter"), 90);
            if (CampaignExtrasPlan.UsesFlockFlyers(context.Target.Chapter))
            {
                SpawnEntry(finder, context, CritterEntry("FlockFlyer"), 91);
            }
        }

        private static CampaignExtrasPlan.Entry CritterEntry(string name) =>
            new CampaignExtrasPlan.Entry(
                0,
                $"{CampaignExtrasPlan.CritterFolder}{name}.prefab",
                null,
                CampaignExtrasPlan.ExtraOption.None
            );

        private static void SpawnEntry(
            CampaignSpotFinder finder,
            AreaContext context,
            CampaignExtrasPlan.Entry entry,
            int slot
        )
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(entry.PrefabPath);
            if (prefab == null)
            {
                return;
            }

            var position = finder.FindSpot(context.Target.Area, entry.PreferWater, context.Placed);
            context.Placed.Add(position);
            var yaw = ((context.Target.Chapter * 73) + (slot * 47)) % 360;
            var instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab, context.Parent);
            instance.transform.SetPositionAndRotation(position, Quaternion.Euler(0f, yaw, 0f));
            WireBreakableId(instance, entry.IdPrefix, context.Target, slot);
            if (entry.HasPairedDoor)
            {
                SpawnGeneratorForDoor(finder, context, instance);
            }
        }

        private static void WireBreakableId(GameObject instance, string idPrefix, ChapterTarget target, int slot)
        {
            if (string.IsNullOrEmpty(idPrefix) || !instance.TryGetComponent<Breakable>(out var breakable))
            {
                return;
            }

            using var serialized = new SerializedObject(breakable);
            CampaignSerialized.Text(serialized, "_id", $"{idPrefix}_ch{target.Chapter}_{target.Area.AreaId}_{slot}");
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void SpawnGeneratorForDoor(CampaignSpotFinder finder, AreaContext context, GameObject doorObject)
        {
            var genPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(
                CampaignExtrasPlan.HazardFolder + "Generator.prefab"
            );
            if (genPrefab == null)
            {
                return;
            }

            var genPosition = finder.Ground(doorObject.transform.position + (doorObject.transform.forward * 4f));
            context.Placed.Add(genPosition);
            var genObject = (GameObject)PrefabUtility.InstantiatePrefab(genPrefab, context.Parent);
            genObject.transform.SetPositionAndRotation(genPosition, doorObject.transform.rotation);
            var door = doorObject.GetComponent<PoweredDoor>();
            var generator = genObject.GetComponent<Generator>();
            using var serialized = new SerializedObject(door);
            CampaignSerialized.Reference(serialized, "_generator", generator);
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        private readonly struct ChapterTarget
        {
            public ChapterTarget(int chapter, string sceneName, StreamingArea area, int areaIndex)
            {
                Chapter = chapter;
                SceneName = sceneName;
                Area = area;
                AreaIndex = areaIndex;
            }

            public int Chapter { get; }
            public string SceneName { get; }
            public StreamingArea Area { get; }
            public int AreaIndex { get; }
        }

        private readonly struct AreaContext
        {
            public AreaContext(ChapterTarget target, Transform parent, List<Vector3> placed)
            {
                Target = target;
                Parent = parent;
                Placed = placed;
            }

            public ChapterTarget Target { get; }
            public Transform Parent { get; }
            public List<Vector3> Placed { get; }
        }
    }
}
