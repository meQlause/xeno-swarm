using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ALS.UI
{
    public class RadarChip
    {
        private const float FontSize = 28f;
        private const float MinimumFontSize = 18f;
        private const float SidePadding = 12f;
        private const float PlateDensity = 1.5f;

        private static readonly Vector2 _middle = new Vector2(0.5f, 0.5f);

        private static readonly Color _plateColor = new Color(1f, 1f, 1f, 0.6f);

        private readonly TMP_Text _label;
        private readonly GameObject _body;
        private string _format;
        private int _number;

        public RadarChip(string name, Transform parent, HudSkin skin, Rect area)
        {
            var body = RuntimeUi.Panel(name, parent, _plateColor);
            body.sprite = skin.Plate;
            body.type = Image.Type.Sliced;
            body.pixelsPerUnitMultiplier = PlateDensity;
            RuntimeUi.Place(body.rectTransform, _middle, area.size, area.position);
            _body = body.gameObject;
            _label = RuntimeUi.Label("Text", body.transform, string.Empty, FontSize);
            skin.AsBody(_label);
            _label.alignment = TextAlignmentOptions.Center;
            RuntimeUi.Stretch(_label.rectTransform, SidePadding);
            TextFit.OneLine(_label, MinimumFontSize);
            Hide();
        }

        public void Show(string format, int number, Color color)
        {
            if (!_body.activeSelf)
            {
                _body.SetActive(true);
            }

            if (number == _number && format == _format)
            {
                return;
            }

            _format = format;
            _number = number;
            _label.color = color;
            _label.SetText(format, number);
        }

        public void Hide()
        {
            if (_body.activeSelf)
            {
                _body.SetActive(false);
            }
        }
    }
}
