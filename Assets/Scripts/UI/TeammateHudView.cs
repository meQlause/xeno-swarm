using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ALS.UI
{
    public class TeammateHudView : MonoBehaviour
    {
        private const float PanelWidth = 220f;
        private const float PanelHeight = 30f;
        private const float NameWidth = 56f;
        private const float NameFontSize = 22f;
        private const float BarInset = 4f;
        private const float DeadAlpha = 0.45f;

        private static readonly Vector2 _topLeft = new Vector2(0f, 1f);
        private static readonly Vector2 _position = new Vector2(24f, -130f);

        private Image _fill;
        private TMP_Text _name;
        private CanvasGroup _group;

        public static TeammateHudView Create(Transform parent)
        {
            var root = RuntimeUi.Rect("TeammateHud", parent);
            RuntimeUi.Place(root, _topLeft, new Vector2(PanelWidth, PanelHeight), _position);
            var view = root.gameObject.AddComponent<TeammateHudView>();
            view.Build(root);
            root.gameObject.SetActive(false);
            return view;
        }

        public void Show(string label, int current, int max)
        {
            var ratio = max > 0 ? Mathf.Clamp01((float)current / max) : 0f;
            _name.text = label;
            _fill.rectTransform.anchorMax = new Vector2(ratio, 1f);
            _fill.color = Color.HSVToRGB(0.4f * ratio, 0.85f, 1f);
            _group.alpha = current > 0 ? 1f : DeadAlpha;
            gameObject.SetActive(true);
        }

        public void Hide() => gameObject.SetActive(false);

        private void Build(RectTransform root)
        {
            _group = root.gameObject.AddComponent<CanvasGroup>();
            var backdrop = RuntimeUi.Panel("Backdrop", root, UiPalette.GlassCard);
            RuntimeUi.Stretch(backdrop.rectTransform);
            _name = RuntimeUi.Label("Name", root, string.Empty, NameFontSize);
            _name.color = UiPalette.Normal;
            _name.fontStyle = FontStyles.Bold;
            _name.alignment = TextAlignmentOptions.MidlineLeft;
            RuntimeUi.Place(
                _name.rectTransform,
                _topLeft,
                new Vector2(NameWidth, PanelHeight),
                new Vector2(BarInset, 0f)
            );
            var track = RuntimeUi.Panel("Track", root, UiPalette.GlassTrack);
            var trackRect = track.rectTransform;
            trackRect.anchorMin = Vector2.zero;
            trackRect.anchorMax = Vector2.one;
            trackRect.offsetMin = new Vector2(NameWidth + BarInset, BarInset);
            trackRect.offsetMax = new Vector2(-BarInset, -BarInset);
            _fill = RuntimeUi.Panel("Fill", trackRect, Color.green);
            RuntimeUi.Stretch(_fill.rectTransform);
        }
    }
}
