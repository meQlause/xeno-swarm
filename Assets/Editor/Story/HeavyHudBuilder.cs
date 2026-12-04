using ALS.UI;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace ALS.Editor
{
    public static class HeavyHudBuilder
    {
        private const string FillSprite = "UI/Skin/Background.psd";
        private static readonly Vector2 _size = new Vector2(120f, 120f);
        private static readonly Vector2 _position = new Vector2(-825f, 455f);
        private static readonly Color _chargeColor = new Color(0.35f, 0.9f, 1f);
        private static readonly Color _statusColor = new Color(1f, 0.85f, 0.3f);

        public static void Add(StoryHudView hud)
        {
            var group = UiFactory.Rect("HeavyGroup", hud.transform);
            UiFactory.Place(group, new Vector2(1f, 0f), _size, _position);
            group.pivot = new Vector2(0.5f, 0.5f);
            var view = group.gameObject.AddComponent<HeavyHudView>();
            var swap = UiFactory.Button("Swap", group, "SWAP", _size);
            UiFactory.Stretch(swap.GetComponent<RectTransform>(), Vector2.zero, Vector2.zero);
            swap.GetComponentInChildren<TMP_Text>().fontSize = 32f;
            UiFactory.Wire(view, "_swap", swap);
            UiFactory.Wire(view, "_group", group.gameObject);
            UiFactory.Wire(view, "_ammo", Caption(group, "Ammo", 36f, 85f));
            UiFactory.Wire(view, "_status", Colored(Caption(group, "Status", 26f, -82f), _statusColor));
            AddCharge(view, group);
            UiFactory.Wire(hud, "_heavy", view);
            group.gameObject.SetActive(false);
        }

        private static TMP_Text Caption(Transform parent, string name, float size, float offset)
        {
            var label = UiFactory.Label(name, parent, string.Empty, size);
            label.textWrappingMode = TextWrappingModes.NoWrap;
            UiFactory.Place(
                label.rectTransform,
                new Vector2(0.5f, 0.5f),
                new Vector2(260f, 44f),
                new Vector2(0f, offset)
            );
            label.rectTransform.pivot = new Vector2(0.5f, 0.5f);
            return label;
        }

        private static TMP_Text Colored(TMP_Text label, Color color)
        {
            label.color = color;
            return label;
        }

        private static void AddCharge(HeavyHudView view, Transform parent)
        {
            var root = UiFactory.Flat("Charge", parent, new Color(0f, 0f, 0f, 0.6f));
            UiFactory.Place(root.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(150f, 16f), new Vector2(0f, 128f));
            root.rectTransform.pivot = new Vector2(0.5f, 0.5f);
            var fill = UiFactory.Flat("Fill", root.transform, _chargeColor);
            fill.sprite = AssetDatabase.GetBuiltinExtraResource<Sprite>(FillSprite);
            fill.type = Image.Type.Filled;
            fill.fillMethod = Image.FillMethod.Horizontal;
            fill.fillAmount = 0f;
            UiFactory.Stretch(fill.rectTransform, new Vector2(2f, 2f), new Vector2(-2f, -2f));
            UiFactory.Wire(view, "_chargeRoot", root.gameObject);
            UiFactory.Wire(view, "_charge", fill);
            root.gameObject.SetActive(false);
        }
    }
}
