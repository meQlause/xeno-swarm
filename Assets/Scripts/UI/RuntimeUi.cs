using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ALS.UI
{
    public static class RuntimeUi
    {
        public static RectTransform Rect(string name, Transform parent)
        {
            var holder = new GameObject(name, typeof(RectTransform));
            holder.transform.SetParent(parent, false);
            return (RectTransform)holder.transform;
        }

        public static void Stretch(RectTransform rect, float padX = 0f, float padY = 0f)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = new Vector2(padX, padY);
            rect.offsetMax = new Vector2(-padX, -padY);
        }

        public static void Place(RectTransform rect, Vector2 anchor, Vector2 size, Vector2 position)
        {
            rect.anchorMin = anchor;
            rect.anchorMax = anchor;
            rect.pivot = anchor;
            rect.sizeDelta = size;
            rect.anchoredPosition = position;
        }

        public static Image Panel(string name, Transform parent, Color color)
        {
            var image = Rect(name, parent).gameObject.AddComponent<Image>();
            image.color = color;
            image.raycastTarget = false;
            return image;
        }

        public static TMP_Text Label(string name, Transform parent, string text, float size)
        {
            var label = Rect(name, parent).gameObject.AddComponent<TextMeshProUGUI>();
            label.text = text;
            label.fontSize = size;
            label.raycastTarget = false;
            return label;
        }

        public static Button Button(string name, Transform parent, Color color, string text)
        {
            var image = Rect(name, parent).gameObject.AddComponent<Image>();
            image.color = color;
            var button = image.gameObject.AddComponent<Button>();
            button.targetGraphic = image;
            var label = Label("Label", image.transform, text, 24f);
            label.alignment = TextAlignmentOptions.Center;
            label.fontStyle = FontStyles.Bold;
            Stretch(label.rectTransform);
            return button;
        }

        public static void AddSegments(Transform parent, int count, Color color)
        {
            for (var index = 1; index < count; index++)
            {
                var fraction = (float)index / count;
                var divider = Panel("Segment", parent, color);
                var rect = divider.rectTransform;
                rect.anchorMin = new Vector2(fraction, 0f);
                rect.anchorMax = new Vector2(fraction, 1f);
                rect.pivot = new Vector2(0.5f, 0.5f);
                rect.sizeDelta = new Vector2(2f, 0f);
                rect.anchoredPosition = Vector2.zero;
            }
        }

        public static Image AddTopTrim(Transform parent, float thickness, Color color)
        {
            var trim = Panel("TopTrim", parent, color);
            var rect = trim.rectTransform;
            rect.anchorMin = new Vector2(0f, 1f);
            rect.anchorMax = new Vector2(1f, 1f);
            rect.pivot = new Vector2(0.5f, 1f);
            rect.sizeDelta = new Vector2(0f, thickness);
            rect.anchoredPosition = Vector2.zero;
            return trim;
        }

        public static Image AddSideTrim(Transform parent, bool isRight, float thickness, Color color)
        {
            var edgeX = isRight ? 1f : 0f;
            var trim = Panel(isRight ? "RightTrim" : "LeftTrim", parent, color);
            var rect = trim.rectTransform;
            rect.anchorMin = new Vector2(edgeX, 0f);
            rect.anchorMax = new Vector2(edgeX, 1f);
            rect.pivot = new Vector2(edgeX, 0.5f);
            rect.sizeDelta = new Vector2(thickness, 0f);
            rect.anchoredPosition = Vector2.zero;
            return trim;
        }
    }
}
