using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ALS.UI
{
    public static class SkinButton
    {
        private const float HeadingShare = 0.36f;
        private const float DetailShare = 0.21f;
        private const float MinimumSize = 18f;
        private const float SidePadding = 40f;

        private static readonly Color _glassColor = new Color(1f, 1f, 1f, 0.82f);

        public static Button Create(string heading, Transform parent, HudSkin skin, Vector2 size)
        {
            var face = RuntimeUi.Panel(heading, parent, _glassColor);
            face.sprite = skin.Button;
            face.raycastTarget = true;
            face.rectTransform.sizeDelta = size;
            var button = face.gameObject.AddComponent<Button>();
            button.targetGraphic = face;
            PressFeel.Attach(button, skin);
            var label = Line("Heading", face.transform, skin, size.y * HeadingShare);
            label.text = heading;
            return button;
        }

        public static TMP_Text AddDetail(Button button, HudSkin skin, Color color)
        {
            var height = ((RectTransform)button.transform).sizeDelta.y;
            var heading = (RectTransform)button.transform.Find("Heading");
            heading.anchoredPosition = new Vector2(0f, height * 0.13f);
            var detail = Line("Detail", button.transform, skin, height * DetailShare);
            detail.rectTransform.anchoredPosition = new Vector2(0f, height * -0.21f);
            detail.color = color;
            return detail;
        }

        private static TMP_Text Line(string label, Transform parent, HudSkin skin, float size)
        {
            var text = SkinParts.Text(label, parent, skin, size);
            text.alignment = TextAlignmentOptions.Center;
            RuntimeUi.Stretch(text.rectTransform, SidePadding);
            TextFit.OneLine(text, MinimumSize);
            return text;
        }
    }
}
