using TMPro;
using UnityEngine;

namespace ALS.UI
{
    public class RadarChip
    {
        private const float FontSize = 28f;

        private static readonly Vector2 _middle = new Vector2(0.5f, 0.5f);

        private readonly TMP_Text _label;
        private readonly GameObject _body;
        private string _format;
        private int _number;

        public RadarChip(string name, Transform parent, HudSkin skin, Rect area)
        {
            _label = SkinParts.Chip(name, parent, skin, FontSize);
            var plate = (RectTransform)_label.transform.parent;
            RuntimeUi.Place(plate, _middle, area.size, area.position);
            _body = plate.gameObject;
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
