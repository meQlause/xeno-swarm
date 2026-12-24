using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ALS.UI
{
    public class ShieldBarView : MonoBehaviour
    {
        private const float LabelSize = 26f;
        private const float InsetX = 14f;
        private const float InsetY = 9f;
        private const string Format = "SHIELD {0}";

        private static readonly Vector2 _topLeft = new Vector2(0f, 1f);
        private static readonly Vector2 _size = new Vector2(330f, 42f);
        private static readonly Vector2 _place = new Vector2(116f, -90f);
        private static readonly Color _fillColor = new Color32(40, 146, 220, 215);

        private Image _fill;
        private TMP_Text _label;
        private int _shown = -1;

        public static ShieldBarView Create(Transform parent)
        {
            var root = RuntimeUi.Rect("ShieldBar", parent);
            RuntimeUi.Place(root, _topLeft, _size, _place);
            var view = root.gameObject.AddComponent<ShieldBarView>();
            view.Build();
            root.gameObject.SetActive(false);
            return view;
        }

        public void Set(int shield, int max)
        {
            if (shield == _shown)
            {
                return;
            }

            _shown = shield;
            gameObject.SetActive(shield > 0);
            UiFill.Set(_fill, (float)shield / Mathf.Max(1, Mathf.Max(max, shield)));
            _label.SetText(Format, shield);
        }

        private void Build()
        {
            _label = SkinParts.Chip("Plate", transform, HudSkin.Load(), LabelSize);
            var plate = (RectTransform)_label.transform.parent;
            RuntimeUi.Stretch(plate);
            var track = RuntimeUi.Rect("Track", plate);
            RuntimeUi.Stretch(track, InsetX, InsetY);
            _fill = RuntimeUi.Panel("Fill", track, _fillColor);
            RuntimeUi.Stretch(_fill.rectTransform);
            _label.transform.SetAsLastSibling();
        }
    }
}
