using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ALS.UI
{
    public static class SkinParts
    {
        private const float ShadowDrop = 6f;

        private static readonly Color _shadowColor = new Color(0f, 0f, 0f, 0.55f);

        public static RectTransform Frame(string name, Transform parent, Sprite sprite)
        {
            var root = RuntimeUi.Rect(name, parent);
            var shadow = Sliced("Shadow", root, sprite, _shadowColor);
            shadow.rectTransform.offsetMin = new Vector2(0f, -ShadowDrop);
            shadow.rectTransform.offsetMax = new Vector2(0f, -ShadowDrop);
            shadow.fillCenter = false;
            Sliced("Face", root, sprite, Color.white).fillCenter = false;
            return root;
        }

        public static TMP_Text Text(string name, Transform parent, HudSkin skin, float size)
        {
            var label = RuntimeUi.Label(name, parent, string.Empty, size);
            skin.AsBody(label);
            label.color = UiPalette.Normal;
            return label;
        }

        private static Image Sliced(string name, Transform parent, Sprite sprite, Color color)
        {
            var image = RuntimeUi.Panel(name, parent, color);
            image.sprite = sprite;
            image.type = Image.Type.Sliced;
            RuntimeUi.Stretch(image.rectTransform);
            return image;
        }
    }
}
