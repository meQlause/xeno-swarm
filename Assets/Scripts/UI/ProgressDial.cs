using System;
using ALS.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ALS.UI
{
    public class ProgressDial : MonoBehaviour
    {
        private const float DialSize = 300f;
        private const float TipSize = 36f;
        private const float CountSize = 78f;
        private const float TitleSize = 52f;
        private const float MinimumSize = 26f;
        private const float KickerSize = 30f;
        private const float SpinDegreesPerSecond = -140f;
        private const float SpinnerSize = 236f;
        private const string PercentFormat = "{0}%";

        private static readonly Vector2 _middle = new Vector2(0.5f, 0.5f);
        private static readonly Vector2 _dialPlace = new Vector2(0f, 60f);
        private static readonly Color _backColor = new Color32(6, 14, 20, 175);

        private ReloadDialSprites _sprites;
        private RadarSprites _shapes;
        private Func<float> _source;
        private RectTransform _dial;
        private RectTransform _spinner;
        private Image _arc;
        private RectTransform _tip;
        private TMP_Text _count;
        private TMP_Text _kicker;
        private TMP_Text _title;
        private float _shown;
        private int _shownPercent = -1;

        public bool IsFull => _shown >= 1f;

        public static ProgressDial Create(Transform parent)
        {
            var root = RuntimeUi.Rect("ProgressDial", parent);
            RuntimeUi.Stretch(root);
            var dial = root.gameObject.AddComponent<ProgressDial>();
            dial.Build();
            root.gameObject.SetActive(false);
            return dial;
        }

        public void Begin(string kicker, string title, Func<float> source)
        {
            _source = source;
            _kicker.text = kicker;
            _title.text = title;
            var real = source();
            _shown = real >= 1f ? 1f : 0f;
            _dial.gameObject.SetActive(real < 1f);
            gameObject.SetActive(true);
            Render();
        }

        private void Update()
        {
            _shown = LoadingRules.Advance(_shown, _source(), Time.unscaledDeltaTime);
            _spinner.Rotate(0f, 0f, SpinDegreesPerSecond * Time.unscaledDeltaTime);
            Render();
        }

        private void Render()
        {
            _arc.fillAmount = ReloadDialSprites.ArcFill(_shown);
            _tip.anchoredPosition = ReloadDialSprites.PointOnArc(_shown, DialSize);
            var percent = LoadingRules.Percent(_shown);
            if (percent != _shownPercent)
            {
                _shownPercent = percent;
                _count.SetText(PercentFormat, percent);
            }
        }

        private void Build()
        {
            _sprites = ReloadDialSprites.Create();
            _shapes = RadarSprites.Create();
            PlanetBackdrop.Create(transform);
            _dial = RuntimeUi.Rect("Dial", transform);
            RuntimeUi.Place(_dial, _middle, new Vector2(DialSize, DialSize), _dialPlace);
            Layer("Back", _sprites.Back, _backColor, DialSize);
            _spinner = Layer("Spinner", _shapes.Beam, UiPalette.Cooling, SpinnerSize).rectTransform;
            _arc = Layer("Arc", _sprites.Arc, UiPalette.Cooling, DialSize);
            _arc.type = Image.Type.Filled;
            _arc.fillMethod = Image.FillMethod.Radial360;
            _arc.fillOrigin = (int)Image.Origin360.Bottom;
            _arc.fillClockwise = true;
            _tip = Layer("Tip", _sprites.Dot, UiPalette.Normal, TipSize).rectTransform;
            var skin = HudSkin.Load();
            _count = Text(skin, "Count", CountSize, 0f);
            _kicker = Text(skin, "Kicker", KickerSize, _dialPlace.y - 196f);
            _kicker.color = UiPalette.Cooling;
            _title = Text(skin, "Title", TitleSize, _dialPlace.y - 250f);
            _count.transform.SetParent(_dial, false);
        }

        private Image Layer(string label, Sprite sprite, Color color, float size)
        {
            var image = RuntimeUi.Panel(label, _dial, color);
            image.sprite = sprite;
            RuntimeUi.Place(image.rectTransform, _middle, new Vector2(size, size), Vector2.zero);
            return image;
        }

        private TMP_Text Text(HudSkin skin, string label, float size, float height)
        {
            var text = SkinParts.Text(label, transform, skin, size);
            text.alignment = TextAlignmentOptions.Center;
            RuntimeUi.Place(text.rectTransform, _middle, new Vector2(1500f, size * 1.4f), new Vector2(0f, height));
            TextFit.OneLine(text, MinimumSize);
            return text;
        }

        private void OnDestroy()
        {
            _sprites.Release();
            _shapes.Release();
        }
    }
}
