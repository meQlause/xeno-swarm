using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ALS.UI
{
    public class ButtonBody
    {
        private const float VisibleShare = 0.8f;
        private const float IconShare = 0.4f;
        private const float IconShadowDrop = -3f;
        private const float CountShare = 0.32f;
        private const float CountMinimum = 16f;
        private const float ReasonShare = 0.17f;
        private const float ReasonMinimum = 10f;
        private const float ReasonHeight = -0.265f;
        private const float CountPlace = -0.045f;
        private const float BadgeShare = 0.21f;
        private const float BadgePlace = 0.215f;
        private const float GrooveAlpha = 0.3f;

        private static readonly Vector2 _middle = new Vector2(0.5f, 0.5f);
        private static readonly Color _shadeColor = new Color(0.01f, 0.02f, 0.03f, 0.5f);
        private static readonly Color _shadowColor = new Color(0f, 0f, 0f, 0.6f);

        private readonly float _side;
        private readonly HudSkin _skin;

        public ButtonBody(RectTransform root, ButtonArt art, HudSkin skin, ButtonLook look)
        {
            _side = root.sizeDelta.x;
            _skin = skin;
            Whole = RuntimeUi.Rect("Body", root);
            RuntimeUi.Place(Whole, _middle, new Vector2(_side, _side), Vector2.zero);
            Layer("Glass", art.Glass, Color.white);
            Light = Layer("Light", art.Fill, Color.clear);
            Shade = Layer("Shade", art.Fill, _shadeColor);
            Layer("Groove", art.Line, new Color(look.Accent.r, look.Accent.g, look.Accent.b, GrooveAlpha));
            Rim = Layer("Rim", art.Line, look.Accent);
            Sweep(Shade, false);
            Sweep(Rim, true);
            var glyph = art.GlyphOf(look.Glyph);
            IconShadow = Icon("IconShadow", glyph, _shadowColor, IconShadowDrop);
            Mark = Icon("Icon", glyph, UiPalette.Normal, 0f);
            Count = Text("Count", CountShare, CountMinimum, new Vector2(0f, CountPlace));
            Reason = Text("Reason", ReasonShare, ReasonMinimum, new Vector2(0f, ReasonHeight));
            Badge = Text("Badge", BadgeShare, CountMinimum, new Vector2(BadgePlace, BadgePlace));
            Flash = Layer("Flash", art.Glow, Color.clear);
        }

        public RectTransform Whole { get; }

        public Image Light { get; }

        public Image Rim { get; }

        public Image Mark { get; }

        public Image IconShadow { get; }

        public Image Shade { get; }

        public Image Flash { get; }

        public TMP_Text Count { get; }

        public TMP_Text Reason { get; }

        public TMP_Text Badge { get; }

        private static void Sweep(Image image, bool isClockwise)
        {
            image.type = Image.Type.Filled;
            image.fillMethod = Image.FillMethod.Radial360;
            image.fillOrigin = (int)Image.Origin360.Top;
            image.fillClockwise = isClockwise;
        }

        private Image Layer(string label, Sprite sprite, Color color)
        {
            var image = RuntimeUi.Panel(label, Whole, color);
            image.sprite = sprite;
            var size = _side * VisibleShare / ButtonArt.LineReach;
            RuntimeUi.Place(image.rectTransform, _middle, new Vector2(size, size), Vector2.zero);
            return image;
        }

        private Image Icon(string label, Sprite sprite, Color color, float drop)
        {
            var image = RuntimeUi.Panel(label, Whole, color);
            image.sprite = sprite;
            image.preserveAspect = true;
            var size = _side * IconShare;
            RuntimeUi.Place(image.rectTransform, _middle, new Vector2(size, size), new Vector2(0f, drop));
            return image;
        }

        private TMP_Text Text(string label, float share, float minimum, Vector2 place)
        {
            var text = SkinParts.Text(label, Whole, _skin, _side * share);
            text.alignment = TextAlignmentOptions.Center;
            var area = new Vector2(_side * (VisibleShare - Mathf.Abs(place.x * 2f)), _side * share * 1.4f);
            RuntimeUi.Place(text.rectTransform, _middle, area, place * _side);
            TextFit.OneLine(text, minimum);
            return text;
        }
    }
}
