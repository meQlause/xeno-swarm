using ALS.Game;
using ALS.Progression;
using ALS.UI;
using UnityEditor;
using UnityEngine;

namespace ALS.Editor
{
    public static class LootKitPatcher
    {
        private const string KitPath = "Assets/Prefabs/Progression/StoryKit.prefab";
        private const string LootData = "Assets/Data/Map/Loot/";
        private const string LootFolder = "Assets/Prefabs/Progression/Loot/";
        private const string FxFolder = "Assets/VFX/Prefabs/";

        [MenuItem("ALS/Story/Patch Loot Prefabs")]
        public static void Patch()
        {
            var uiPath = StoryUiBuilder.Folder + "/StoryUi.prefab";
            var ui = PrefabUtility.LoadPrefabContents(uiPath);
            var hud = ui.GetComponentInChildren<StoryHudView>(true);
            if (new SerializedObject(hud).FindProperty("_medkit").objectReferenceValue == null)
            {
                MedkitButtonBuilder.Add(hud);
            }

            if (new SerializedObject(hud).FindProperty("_heavy").objectReferenceValue == null)
            {
                HeavyHudBuilder.Add(hud);
            }

            var page = ui.GetComponentInChildren<UpgradePage>(true);
            if (new SerializedObject(page).FindProperty("_rows").arraySize < UpgradePageBuilder.RowCount)
            {
                UpgradePageBuilder.AddRow(page);
            }

            Save(ui, uiPath);
            var kit = PrefabUtility.LoadPrefabContents(KitPath);
            WireKit(kit.GetComponent<StoryKit>());
            Save(kit, KitPath);
            AssetDatabase.SaveAssets();
        }

        private static void WireKit(StoryKit kit)
        {
            var field = kit.GetComponentInChildren<HealPickupField>(true);
            if (field == null)
            {
                field = new GameObject("HealField").AddComponent<HealPickupField>();
                field.transform.SetParent(kit.transform, false);
                UiFactory.Wire(field, "_data", AssetDatabase.LoadAssetAtPath<Object>(LootData + "HealPickup.asset"));
            }

            UiFactory.Wire(kit, "_healField", field);
            UiFactory.Wire(kit, "_barrelBlast", Particle("VFX_BarrelExplosion"));
            UiFactory.Wire(kit, "_hatchBurst", Particle("VFX_CrawlerDeath"));
            UiFactory.Wire(kit, "_heavyFeel", HeavyAudioBuilder.Build());
            HeavyAudioBuilder.BuildWorld();
            UiFactory.Wire(
                kit,
                "_ammoPrefab",
                AssetDatabase.LoadAssetAtPath<AmmoPickup>(LootFolder + "AmmoPickup.prefab")
            );
        }

        private static ParticleSystem Particle(string name)
        {
            return AssetDatabase
                .LoadAssetAtPath<GameObject>(FxFolder + name + ".prefab")
                .GetComponent<ParticleSystem>();
        }

        private static void Save(GameObject root, string path)
        {
            PrefabUtility.SaveAsPrefabAsset(root, path);
            PrefabUtility.UnloadPrefabContents(root);
        }
    }
}
