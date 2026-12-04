using ALS.UI;
using TMPro;
using UnityEditor;
using UnityEngine;

namespace ALS.Editor
{
    public static class UpgradePageBuilder
    {
        public const int RowCount = 4;
        private const float RowHeight = 90f;
        private const float RowGap = 8f;
        private const float ButtonHeight = 70f;

        public static UpgradePage Build(Transform page)
        {
            var rows = new Object[RowCount];
            for (var index = 0; index < RowCount; index++)
            {
                rows[index] = BuildRow(page, index);
            }

            var upgradePage = page.gameObject.AddComponent<UpgradePage>();
            WeaponPageBuilder.Add(upgradePage, page);
            UiFactory.WireAll(upgradePage, "_rows", rows);
            page.gameObject.SetActive(false);
            return upgradePage;
        }

        public static void AddRow(UpgradePage page)
        {
            var serialized = new SerializedObject(page);
            var rows = serialized.FindProperty("_rows");
            var index = rows.arraySize;
            var row = BuildRow(page.transform, index);
            rows.arraySize = index + 1;
            rows.GetArrayElementAtIndex(index).objectReferenceValue = row;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        private static UpgradeRow BuildRow(Transform page, int index)
        {
            var panel = UiFactory.Panel("Row" + index, page, new Color(0.08f, 0.14f, 0.16f, 1f));
            var rect = panel.rectTransform;
            var offset = new Vector2(0f, -((RowHeight + RowGap) * index) - WeaponPageBuilder.SelectorHeight - 20f);
            UiFactory.Place(rect, new Vector2(0.5f, 1f), new Vector2(1500f, RowHeight), offset);
            var row = panel.gameObject.AddComponent<UpgradeRow>();
            UiFactory.Wire(row, "_title", Cell(rect, "Title", new Vector2(0f, 0.5f), 60f));
            UiFactory.Wire(row, "_tier", Cell(rect, "Tier", new Vector2(0.5f, 0.5f), -100f));
            UiFactory.Wire(row, "_price", Cell(rect, "Price", new Vector2(1f, 0.5f), -520f));
            var buy = UiFactory.Button("Buy", rect, "BUY", new Vector2(300f, ButtonHeight));
            UiFactory.Place(
                buy.GetComponent<RectTransform>(),
                new Vector2(1f, 0.5f),
                new Vector2(300f, ButtonHeight),
                new Vector2(-20f, 0f)
            );
            UiFactory.Wire(row, "_buy", buy);
            return row;
        }

        private static TMP_Text Cell(RectTransform row, string name, Vector2 anchor, float offset)
        {
            var label = UiFactory.Label(name, row, name, 40f);
            UiFactory.Place(label.rectTransform, anchor, new Vector2(420f, 80f), new Vector2(offset, 0f));
            label.alignment = anchor.x < 0.5f ? TextAlignmentOptions.MidlineLeft : TextAlignmentOptions.Midline;
            return label;
        }
    }
}
