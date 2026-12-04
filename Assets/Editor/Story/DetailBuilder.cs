using ALS.UI;
using TMPro;
using UnityEngine;

namespace ALS.Editor
{
    public static class DetailBuilder
    {
        public static SkillDetailPanel Build(Transform page)
        {
            var panel = UiFactory.Panel("Detail", page, new Color(0.08f, 0.14f, 0.16f, 1f));
            var rect = panel.rectTransform;
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = new Vector2(1f, 0f);
            rect.pivot = new Vector2(0.5f, 0f);
            rect.sizeDelta = new Vector2(0f, 240f);
            rect.anchoredPosition = Vector2.zero;
            var detail = panel.gameObject.AddComponent<SkillDetailPanel>();
            UiFactory.Wire(detail, "_title", Text(rect, "Title", new Vector2(0f, 1f), new Vector2(760f, 56f)));
            UiFactory.Wire(detail, "_description", Description(rect));
            var status = Text(rect, "Status", Vector2.one, new Vector2(460f, 56f));
            status.rectTransform.anchoredPosition = new Vector2(-20f, -15f);
            status.alignment = TextAlignmentOptions.Right;
            UiFactory.Wire(detail, "_status", status);
            var unlock = UiFactory.Button("Unlock", rect, "UNLOCK", new Vector2(420f, 100f));
            UiFactory.Place(
                unlock.GetComponent<RectTransform>(),
                new Vector2(1f, 0f),
                new Vector2(420f, 100f),
                new Vector2(-20f, 20f)
            );
            UiFactory.Wire(detail, "_unlock", unlock);
            panel.gameObject.SetActive(false);
            return detail;
        }

        private static TMP_Text Description(RectTransform parent)
        {
            var text = Text(parent, "Description", new Vector2(0f, 1f), new Vector2(1000f, 110f));
            text.rectTransform.anchoredPosition = new Vector2(20f, -75f);
            text.textWrappingMode = TextWrappingModes.Normal;
            return text;
        }

        private static TMP_Text Text(RectTransform parent, string name, Vector2 anchor, Vector2 size)
        {
            var label = UiFactory.Label(name, parent, name, 34f);
            UiFactory.Place(label.rectTransform, anchor, size, new Vector2(anchor.x < 0.5f ? 20f : -20f, -15f));
            label.alignment = TextAlignmentOptions.TopLeft;
            return label;
        }
    }
}
