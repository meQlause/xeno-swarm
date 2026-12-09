using ALS.UI;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace ALS.Editor
{
    public static class MedkitButtonBuilder
    {
        private const string IconPath = "Assets/UI/Sprites/HUD/UI_Icon_Heart.png";
        private static readonly Vector2 _size = new Vector2(92f, 92f);
        private static readonly Vector2 _position = new Vector2(-510f, 165f);

        public static void Add(StoryHudView hud)
        {
            var button = UiFactory.Button("Medkit", hud.transform, string.Empty, _size);
            var action = HudLayoutBuilder.ConfigureCircleButton(button, _size, _position);
            var icon = UiFactory.Flat("Icon", button.transform, new Color(1f, 0.35f, 0.35f));
            icon.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(IconPath);
            icon.raycastTarget = false;
            icon.preserveAspect = true;
            var count = UiFactory.Label("Count", button.transform, "0", 34f);
            ApplyStyle(button);
            UiFactory.Wire(hud, "_medkit", button);
            UiFactory.Wire(hud, "_medkitRing", action);
            UiFactory.Wire(hud, "_medkitCount", count);
        }

        public static void ApplyStyle(Button button)
        {
            var icon = button.transform.Find("Icon") as RectTransform;
            if (icon != null)
            {
                UiFactory.Stretch(icon, new Vector2(18f, 18f), new Vector2(-18f, -18f));
            }

            var count = button.transform.Find("Count");
            if (count != null)
            {
                var label = count.GetComponent<TMP_Text>();
                label.fontSize = 34f;
                UiFactory.Place(label.rectTransform, new Vector2(1f, 0f), new Vector2(48f, 40f), new Vector2(6f, -6f));
            }
        }
    }
}
