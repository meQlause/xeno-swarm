using System;
using System.Linq;
using ALS.Enemies;
using ALS.Game;
using ALS.Progression;
using UnityEditor;
using UnityEngine;

namespace ALS.Editor.Campaign
{
    internal static class CampaignGameplay
    {
        private const string WorkbenchPath = "Assets/Prefabs/Progression/Workbench.prefab";
        private const string PickupModels = "Assets/Prefabs/Progression";
        private const string PickupDataPath = "Assets/Data/Progression/Story";

        internal static void Configure(ChapterDirector director, Terrain terrain, CampaignSceneData plan)
        {
            var root = director.transform.parent;
            var checkpointRoot = Child(root, "Checkpoints");
            var zoneRoot = Child(root, "Zones");
            var lootRoot = Child(root, "Secrets");
            var checkpoints = plan.Markers.Where(marker => marker.Kind == "checkpoint").ToArray();
            var workbenches = Array.ConvertAll(checkpoints, marker => CheckpointAt(checkpointRoot, terrain, marker));
            var triggers = plan.Markers.Where(marker => !IsPickup(marker) && marker.Kind != "checkpoint");
            var zones = triggers.Select(marker => ZoneAt(zoneRoot, terrain, marker, plan)).ToList();
            zones.Add(ExitAt(zoneRoot, terrain, plan, checkpoints.LastOrDefault()));
            foreach (var marker in plan.Markers.Where(IsPickup))
            {
                PickupAt(lootRoot, terrain, marker);
            }

            using var serialized = new SerializedObject(director);
            CampaignSerialized.Text(serialized, "_chapterId", plan.Prefix.ToLowerInvariant());
            CampaignSerialized.Text(serialized, "_chapterTitle", plan.Label);
            CampaignSerialized.References(serialized, "_zones", zones);
            CampaignSerialized.References(serialized, "_checkpoints", workbenches);
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        private static Checkpoint CheckpointAt(Transform parent, Terrain terrain, CampaignMarker marker)
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(WorkbenchPath);
            var instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab, parent);
            instance.name = marker.Label;
            instance.transform.position = CampaignTerrain.Ground(terrain, marker.Position);
            var checkpoint = instance.GetComponent<Checkpoint>();
            using var serialized = new SerializedObject(checkpoint);
            CampaignSerialized.Text(serialized, "_id", marker.MarkerId);
            serialized.FindProperty("_radius").floatValue = marker.Radius;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            return checkpoint;
        }

        private static ChapterZone ZoneAt(
            Transform parent,
            Terrain terrain,
            CampaignMarker marker,
            CampaignSceneData plan
        )
        {
            var node = Child(parent, $"{marker.MarkerId} Ã‚Â· {marker.Label}");
            node.position = CampaignTerrain.Ground(terrain, marker.Position);
            var zone = node.gameObject.AddComponent<ChapterZone>();
            SetBounds(node.GetComponent<BoxCollider>(), marker.Radius);
            using var serialized = new SerializedObject(zone);
            CampaignSerialized.Text(serialized, "_id", marker.MarkerId);
            CampaignSerialized.Text(serialized, "_title", marker.Label);
            CampaignSerialized.Texts(serialized, "_prerequisites", CampaignRequirements.For(plan, marker.MarkerId));
            var points = Array.ConvertAll(marker.Spawns, location => SpawnAt(node, terrain, location));
            CampaignSerialized.References(serialized, "_spawnPoints", points);
            CampaignEnemyAssets.WriteKinds(serialized, marker.EnemyKinds);
            if (marker.Kind == "boss" || marker.Kind == "encounter")
            {
                ApplyEncounter(serialized, marker, plan);
            }
            else if (marker.Kind == "story")
            {
                CampaignSerialized.Text(serialized, "_storyMessage", marker.Label);
            }

            serialized.ApplyModifiedPropertiesWithoutUndo();
            return zone;
        }

        private static void ApplyEncounter(SerializedObject zone, CampaignMarker marker, CampaignSceneData plan)
        {
            zone.FindProperty("_recentresFlow").boolValue = true;
            if (marker.Kind == "boss")
            {
                zone.FindProperty("_bossHealth").intValue = 450 + (plan.Index * 90);
                return;
            }

            var path = $"{plan.DataFolder}/Encounter_{marker.MarkerId}.asset";
            var encounter = CampaignSerialized.LoadOrCreate<EncounterData>(path);
            using var serialized = new SerializedObject(encounter);
            serialized.FindProperty("_count").intValue = marker.Count;
            serialized.FindProperty("_intervalSeconds").floatValue = 0.42f;
            serialized.FindProperty("_duration").floatValue = marker.Duration;
            CampaignSerialized.Floats(serialized, "_schedule", marker.Schedule);
            serialized.ApplyModifiedPropertiesWithoutUndo();
            CampaignSerialized.Reference(zone, "_encounter", encounter);
        }

        private static ChapterZone ExitAt(
            Transform parent,
            Terrain terrain,
            CampaignSceneData plan,
            CampaignMarker lastCheckpoint
        )
        {
            var node = Child(parent, "Chapter Exit");
            node.position = CampaignTerrain.Ground(terrain, plan.Exit);
            var zone = node.gameObject.AddComponent<ChapterZone>();
            SetBounds(node.GetComponent<BoxCollider>(), 16f);
            using var serialized = new SerializedObject(zone);
            CampaignSerialized.Text(serialized, "_id", "exit");
            CampaignSerialized.Text(
                serialized,
                "_exitRequirement",
                plan.Markers.LastOrDefault(marker => marker.Kind == "boss")?.MarkerId
            );
            CampaignSerialized.Text(serialized, "_exitCheckpoint", lastCheckpoint?.MarkerId);
            CampaignSerialized.Texts(serialized, "_prerequisites", CampaignRequirements.For(plan, "exit"));
            serialized.FindProperty("_isExit").boolValue = true;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            return zone;
        }

        private static bool IsPickup(CampaignMarker marker)
        {
            return marker.Kind == "ember" || marker.Kind == "scrap_cache";
        }

        private static void PickupAt(Transform parent, Terrain terrain, CampaignMarker marker)
        {
            var prefix = marker.Kind == "ember" ? "Ember" : "Scrap";
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>($"{PickupModels}/{prefix}Pickup.prefab");
            var instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab, parent);
            instance.name = $"{marker.MarkerId} Ã‚Â· {prefix}";
            instance.transform.position = CampaignTerrain.Ground(terrain, marker.Position, 0.45f);
            var placed = instance.AddComponent<PlacedPickup>();
            using var serialized = new SerializedObject(placed);
            var data = AssetDatabase.LoadAssetAtPath<PickupData>($"{PickupDataPath}/{prefix}PickupData.asset");
            CampaignSerialized.Text(serialized, "_id", marker.MarkerId);
            CampaignSerialized.Reference(serialized, "_data", data);
            serialized.FindProperty("_amount").intValue = marker.Kind == "ember" ? 1 : 20;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void SetBounds(BoxCollider collider, float radius)
        {
            collider.isTrigger = true;
            collider.size = new Vector3(radius * 2f, 4f, radius * 2f);
        }

        private static Transform SpawnAt(Transform root, Terrain terrain, Vector3 position)
        {
            var point = Child(root, "Spawn");
            point.position = CampaignTerrain.Ground(terrain, position, 0.15f);
            return point;
        }

        private static Transform Child(Transform parent, string name)
        {
            var node = new GameObject(name).transform;
            node.SetParent(parent, false);
            return node;
        }
    }
}
