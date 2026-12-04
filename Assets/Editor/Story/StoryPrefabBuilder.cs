using System.IO;
using ALS.Game;
using ALS.Progression;
using ALS.UI;
using UnityEditor;
using UnityEngine;

namespace ALS.Editor
{
    public static class StoryPrefabBuilder
    {
        private const string Folder = "Assets/Prefabs/Progression";
        private const string DataFolder = "Assets/Data/Progression/Story";
        private const string ArtFolder = "Assets/Prefabs/Art/CraterKit/";

        [MenuItem("ALS/Story/Build Progression Prefabs")]
        public static void Build()
        {
            Directory.CreateDirectory(Folder);
            var scrap = BuildPickupData(
                "ScrapPickupData",
                Currency.Scrap,
                BuildVisual("ScrapPickup", "Debris_Scrap_A")
            );
            var ember = BuildPickupData("EmberPickupData", Currency.Ember, BuildVisual("EmberPickup", "Ember_Orb"));
            BuildPlaced("ScrapCrate", "Supply_Crate", scrap, 6);
            BuildPlaced("WreckCache", "Debris_Scrap_B", scrap, 15);
            BuildPlaced("EmberShard", "Ember_Orb", ember, 3);
            BuildPlaced("MemoryShard", "Memory_Shard", ember, 5);
            BuildWorkbench();
            BuildKit(scrap, ember);
            AssetDatabase.SaveAssets();
        }

        private static void Art(string name, Transform parent)
        {
            var art = AssetDatabase.LoadAssetAtPath<GameObject>(ArtFolder + name + ".prefab");
            var instance = (GameObject)PrefabUtility.InstantiatePrefab(art, parent);
            instance.transform.localPosition = Vector3.zero;
        }

        private static GameObject BuildVisual(string name, string artName)
        {
            var root = new GameObject(name);
            Art(artName, root.transform);
            return GraphBuilder.SaveTo(root, Folder, name);
        }

        private static PickupData BuildPickupData(string name, Currency currency, GameObject visual)
        {
            var path = DataFolder + "/" + name + ".asset";
            var data = AssetDatabase.LoadAssetAtPath<PickupData>(path);
            if (data == null)
            {
                data = ScriptableObject.CreateInstance<PickupData>();
                AssetDatabase.CreateAsset(data, path);
            }

            var serialized = new SerializedObject(data);
            serialized.FindProperty("_currency").enumValueIndex = (int)currency;
            serialized.FindProperty("_prefab").objectReferenceValue = visual;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            return data;
        }

        private static void BuildPlaced(string name, string artName, PickupData data, int amount)
        {
            var root = new GameObject(name);
            Art(artName, root.transform);
            var placed = root.AddComponent<PlacedPickup>();
            UiFactory.Wire(placed, "_data", data);
            var serialized = new SerializedObject(placed);
            serialized.FindProperty("_amount").intValue = amount;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            GraphBuilder.SaveTo(root, Folder, name);
        }

        private static void BuildWorkbench()
        {
            var root = new GameObject("Workbench");
            Art("Checkpoint_Workbench", root.transform);
            var respawn = new GameObject("RespawnPoint").transform;
            respawn.SetParent(root.transform, false);
            respawn.localPosition = new Vector3(0f, 0f, 2f);
            var checkpoint = root.AddComponent<Checkpoint>();
            UiFactory.Wire(checkpoint, "_respawnPoint", respawn);
            UiFactory.Wire(root.AddComponent<Workbench>(), "_checkpoint", checkpoint);
            GraphBuilder.SaveTo(root, Folder, "Workbench");
        }

        private static void BuildKit(PickupData scrap, PickupData ember)
        {
            var root = new GameObject("StoryKit");
            var kit = root.AddComponent<StoryKit>();
            var ui = (GameObject)PrefabUtility.InstantiatePrefab(StoryUiBuilder.Build(), root.transform);
            UiFactory.Wire(kit, "_ui", ui.GetComponent<StoryUi>());
            UiFactory.Wire(kit, "_scrapField", BuildField("ScrapField", root.transform, scrap));
            UiFactory.Wire(kit, "_emberField", BuildField("EmberField", root.transform, ember));
            UiFactory.Wire(kit, "_tree", Load<SkillTree>("SkillTree"));
            UiFactory.Wire(kit, "_economy", Load<StoryEconomyData>("StoryEconomy"));
            UiFactory.WireAll(
                kit,
                "_tracks",
                new Object[]
                {
                    Load<WeaponUpgradeTrack>("Upgrades/TrackPlasmaDamage"),
                    Load<WeaponUpgradeTrack>("Upgrades/TrackCycleRate"),
                    Load<WeaponUpgradeTrack>("Upgrades/TrackHeatSink"),
                }
            );
            SkillKitWiring.Wire(kit);
            GraphBuilder.SaveTo(root, Folder, "StoryKit");
        }

        private static PickupField BuildField(string name, Transform parent, PickupData data)
        {
            var field = new GameObject(name).AddComponent<PickupField>();
            field.transform.SetParent(parent, false);
            UiFactory.Wire(field, "_data", data);
            return field;
        }

        private static TAsset Load<TAsset>(string name)
            where TAsset : Object
        {
            return AssetDatabase.LoadAssetAtPath<TAsset>(DataFolder + "/" + name + ".asset");
        }
    }
}
