using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ALS.UI
{
    public static class RuntimeInput
    {
        private const float FontSize = 30f;
        private const float PadX = 18f;
        private const float PadY = 6f;

        private static readonly Color _fieldColor = new Color(0.03f, 0.05f, 0.08f, 1f);
        private static readonly Color _hintColor = new Color(0.45f, 0.55f, 0.6f, 1f);

        public static TMP_InputField Create(
            Transform parent,
            string hint,
            int characterLimit,
            TouchScreenKeyboardType keys
        )
        {
            var image = RuntimeUi.Rect("Input", parent).gameObject.AddComponent<Image>();
            image.color = _fieldColor;
            image.gameObject.SetActive(false);
            var viewport = RuntimeUi.Rect("Viewport", image.transform);
            RuntimeUi.Stretch(viewport, PadX, PadY);
            viewport.gameObject.AddComponent<RectMask2D>();
            var text = BuildText("Text", viewport, string.Empty, UiPalette.Normal);
            var hintLabel = BuildText("Hint", viewport, hint, _hintColor);
            var field = image.gameObject.AddComponent<TMP_InputField>();
            field.textViewport = viewport;
            field.textComponent = text;
            field.placeholder = hintLabel;
            field.targetGraphic = image;
            field.characterLimit = characterLimit;
            field.keyboardType = keys;
            image.gameObject.SetActive(true);
            return field;
        }

        private static TMP_Text BuildText(string name, Transform parent, string content, Color color)
        {
            var label = RuntimeUi.Label(name, parent, content, FontSize);
            label.alignment = TextAlignmentOptions.MidlineLeft;
            label.color = color;
            RuntimeUi.Stretch(label.rectTransform);
            return label;
        }
    }
}
