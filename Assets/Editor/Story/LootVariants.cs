using ALS.Core;
using ALS.Game;
using ALS.Map;
using UnityEditor;
using UnityEngine;

namespace ALS.Editor
{
    public static class LootVariants
    {
        private const string Data = "Assets/Data/Map/Loot/";
        private const string KitPath = "Assets/Prefabs/Progression/StoryKit.prefab";

        [MenuItem("ALS/Story/Build Living Loot")]
        public static void Build()
        {
            AssetDatabase.Refresh();
            PickupPrefabs.PatchExisting();
            var items = BuildItems();
            LootTables.Configure();
            BuildCrate("TrapCrate", "Trap", BreakKind.Trap, 20);
            BuildCrate("GoldenCrate", "Golden", BreakKind.Golden, 35);
            WireKit(items);
            AssetDatabase.SaveAssets();
        }

        private static ItemPickupData BuildItems()
        {
            var tuning = Asset<LootTuning>(Data + "LootTuning.asset");
            var data = Asset<ItemPickupData>(Data + "ItemPickup.asset");
            var kinds = new[]
            {
                (ItemKind.Overdrive, new Color(0.3f, 0.9f, 1f), PrimitiveType.Cube),
                (ItemKind.Shield, new Color(0.3f, 0.7f, 1f), PrimitiveType.Sphere),
                (ItemKind.Piercing, new Color(0.5f, 1f, 0.9f), PrimitiveType.Capsule),
                (ItemKind.Grenade, new Color(1f, 0.4f, 0.1f), PrimitiveType.Sphere),
                (ItemKind.Lore, new Color(1f, 1f, 1f), PrimitiveType.Cube),
            };
            var serialized = new SerializedObject(data);
            var list = serialized.FindProperty("_prefabs");
            list.arraySize = kinds.Length;
            for (var index = 0; index < kinds.Length; index++)
            {
                var prefab = PickupPrefabs.Item("Item_" + kinds[index].Item1, kinds[index].Item2, kinds[index].Item3);
                var entry = list.GetArrayElementAtIndex(index);
                entry.FindPropertyRelative("_kind").enumValueIndex = (int)kinds[index].Item1;
                entry.FindPropertyRelative("_prefab").objectReferenceValue = prefab;
            }

            serialized.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(tuning);
            return data;
        }

        private static void BuildCrate(string prefabName, string label, BreakKind kind, int health)
        {
            var dataPath = Data + "Breakable_" + label + ".asset";
            var breakable = LootTables.Copy<BreakableData>("Breakable_Crate.asset", "Breakable_" + label + ".asset");
            var serialized = new SerializedObject(breakable);
            serialized.FindProperty("_health").intValue = health;
            serialized.FindProperty("_kind").enumValueIndex = (int)kind;
            serialized.FindProperty("_drops").objectReferenceValue = AssetDatabase.LoadAssetAtPath<DropTable>(
                Data + "Drops_" + label + ".asset"
            );
            serialized.ApplyModifiedPropertiesWithoutUndo();
            var path = PickupPrefabs.LootFolder + prefabName + ".prefab";
            if (AssetDatabase.LoadAssetAtPath<GameObject>(path) == null)
            {
                AssetDatabase.CopyAsset(PickupPrefabs.LootFolder + "SupplyCrate.prefab", path);
            }

            var root = PrefabUtility.LoadPrefabContents(path);
            UiFactory.Wire(
                root.GetComponent<Breakable>(),
                "_data",
                AssetDatabase.LoadAssetAtPath<BreakableData>(dataPath)
            );
            Decorate(root, kind);
            PrefabUtility.SaveAsPrefabAsset(root, path);
            PrefabUtility.UnloadPrefabContents(root);
        }

        private static void Decorate(GameObject root, BreakKind kind)
        {
            var model = root.transform.Find("Model");
            if (kind == BreakKind.Trap && root.GetComponent<TrapRattle>() == null)
            {
                UiFactory.Wire(root.AddComponent<TrapRattle>(), "_model", model);
            }

            if (kind == BreakKind.Golden && root.transform.Find("GoldGlow") == null)
            {
                var gold = new Color(1f, 0.8f, 0.2f);
                model.GetComponentInChildren<Renderer>().sharedMaterial = GlowArt.Emissive("Golden_Crate", gold);
                var halo = GameObject.CreatePrimitive(PrimitiveType.Quad);
                halo.name = "GoldGlow";
                Object.DestroyImmediate(halo.GetComponent<Collider>());
                halo.transform.SetParent(root.transform, false);
                halo.transform.localPosition = new Vector3(0f, 0.6f, 0f);
                halo.transform.localScale = Vector3.one * 2.5f;
                halo.GetComponent<Renderer>().sharedMaterial = GlowArt.Beam(
                    "Golden_Halo",
                    gold,
                    GlowArt.RadialTexture(),
                    1f
                );
            }
        }

        private static void WireKit(ItemPickupData items)
        {
            var kit = PrefabUtility.LoadPrefabContents(KitPath);
            var component = kit.GetComponent<StoryKit>();
            var field = kit.GetComponentInChildren<ItemPickupField>(true);
            if (field == null)
            {
                field = new GameObject("ItemField").AddComponent<ItemPickupField>();
                field.transform.SetParent(kit.transform, false);
                UiFactory.Wire(field, "_data", items);
            }

            UiFactory.Wire(component, "_itemField", field);
            UiFactory.Wire(
                component,
                "_lootTuning",
                AssetDatabase.LoadAssetAtPath<LootTuning>(Data + "LootTuning.asset")
            );
            UiFactory.Wire(
                component,
                "_grenadeBlast",
                AssetDatabase.LoadAssetAtPath<PropData>(Data + "FuelBarrel.asset")
            );
            PrefabUtility.SaveAsPrefabAsset(kit, KitPath);
            PrefabUtility.UnloadPrefabContents(kit);
        }

        private static TAsset Asset<TAsset>(string path)
            where TAsset : ScriptableObject
        {
            var asset = AssetDatabase.LoadAssetAtPath<TAsset>(path);
            if (asset == null)
            {
                asset = ScriptableObject.CreateInstance<TAsset>();
                AssetDatabase.CreateAsset(asset, path);
            }

            return asset;
        }
    }
}
