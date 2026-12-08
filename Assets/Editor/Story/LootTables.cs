using ALS.Core;
using ALS.Map;
using UnityEditor;
using UnityEngine;

namespace ALS.Editor
{
    public static class LootTables
    {
        private const string Data = "Assets/Data/Map/Loot/";

        public static void Configure()
        {
            SetItems(Data + "Drops_Crate.asset", 0.1f, 0.01f, 1);
            SetItems(Data + "Drops_Container.asset", 0.22f, 0.03f, 1);
            var trap = Copy<DropTable>("Drops_Crate.asset", "Drops_Trap.asset");
            SetRange(trap, 2, 4);
            var golden = Copy<DropTable>("Drops_Crate.asset", "Drops_Golden.asset");
            SetItems(Data + "Drops_Golden.asset", 1f, 1f, 3);
            SetScrap(golden, 40, 80);
        }

        public static TAsset Copy<TAsset>(string source, string target)
            where TAsset : Object
        {
            var path = Data + target;
            if (AssetDatabase.LoadAssetAtPath<TAsset>(path) == null)
            {
                AssetDatabase.CopyAsset(Data + source, path);
            }

            return AssetDatabase.LoadAssetAtPath<TAsset>(path);
        }

        private static void SetItems(string path, float chance, float ember, int emberAmount)
        {
            var table = new SerializedObject(AssetDatabase.LoadAssetAtPath<DropTable>(path));
            var list = table.FindProperty("_items");
            var options = new[]
            {
                (ItemKind.Overdrive, 1, 1, 3f, string.Empty),
                (ItemKind.Shield, 1, 1, 3f, string.Empty),
                (ItemKind.Piercing, 1, 1, 2f, string.Empty),
                (ItemKind.Grenade, 1, 3, 4f, string.Empty),
                (ItemKind.Lore, 1, 1, 2f, "log_crew"),
            };
            list.arraySize = options.Length;
            for (var index = 0; index < options.Length; index++)
            {
                var entry = list.GetArrayElementAtIndex(index);
                entry.FindPropertyRelative("_kind").enumValueIndex = (int)options[index].Item1;
                entry.FindPropertyRelative("_minAmount").intValue = options[index].Item2;
                entry.FindPropertyRelative("_maxAmount").intValue = options[index].Item3;
                entry.FindPropertyRelative("_weight").floatValue = options[index].Item4;
                entry.FindPropertyRelative("_loreId").stringValue = options[index].Item5;
            }

            table.FindProperty("_itemChance").floatValue = chance;
            table.FindProperty("_emberChance").floatValue = ember;
            table.FindProperty("_emberAmount").intValue = emberAmount;
            table.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void SetRange(DropTable asset, int minimum, int maximum)
        {
            var table = new SerializedObject(asset);
            table.FindProperty("_trapMin").intValue = minimum;
            table.FindProperty("_trapMax").intValue = maximum;
            table.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void SetScrap(DropTable asset, int minimum, int maximum)
        {
            var table = new SerializedObject(asset);
            var list = table.FindProperty("_scrap");
            list.arraySize = 2;
            list.GetArrayElementAtIndex(0).FindPropertyRelative("_amount").intValue = minimum;
            list.GetArrayElementAtIndex(0).FindPropertyRelative("_weight").floatValue = 1f;
            list.GetArrayElementAtIndex(1).FindPropertyRelative("_amount").intValue = maximum;
            list.GetArrayElementAtIndex(1).FindPropertyRelative("_weight").floatValue = 1f;
            table.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}
