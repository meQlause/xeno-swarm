using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ALS.UI
{
    public class RadarHudView : MonoBehaviour
    {
        private const float Diameter = 112f;
        private const float CenterX = -102f;
        private const float CenterY = -182f;
        private const float PlayerSize = 20f;
        private const float DotSize = 14f;
        private const float RimArrowSize = 18f;
        private const float InnerRadius = 42f;
        private const float RimRadius = 52f;
        private const float LabelOffsetY = -72f;
        private const float LabelWidth = 110f;
        private const float LabelHeight = 26f;
        private const float LabelFontSize = 20f;

        private static readonly Color _backdropColor = new Color(0.05f, 0.08f, 0.11f, 0.86f);
        private static readonly Color _ringColor = new Color(0.24f, 0.66f, 0.78f, 0.9f);
        private static readonly Color _objectiveColor = new Color(1f, 0.78f, 0.16f, 1f);

        private RadarSprites _sprites;
        private RectTransform _playerArrow;
        private RectTransform _targetDot;
        private RectTransform _rimArrow;
        private TMP_Text _distanceLabel;
        private int _lastMeters = -1;
        private bool _hasShownTarget;

        public static RadarHudView Create(Transform parent)
        {
            var root = RuntimeUi.Rect("RadarMinimap", parent);
            root.anchorMin = Vector2.one;
            root.anchorMax = Vector2.one;
            root.pivot = new Vector2(0.5f, 0.5f);
            root.sizeDelta = new Vector2(Diameter, Diameter);
            root.anchoredPosition = new Vector2(CenterX, CenterY);
            var view = root.gameObject.AddComponent<RadarHudView>();
            view.Build();
            return view;
        }

        public void SetState(float playerArrowAngle, RadarSample sample)
        {
            _playerArrow.localRotation = Quaternion.Euler(0f, 0f, playerArrowAngle);
            if (!sample.HasTarget)
            {
                HideTarget();
                return;
            }

            UpdateMarkers(sample);
            UpdateDistance(RadarMath.DisplayMeters(sample.DistanceMeters));
        }

        private Image MakeIcon(string name, Sprite sprite, Color color, float size)
        {
            var image = RuntimeUi.Panel(name, transform, color);
            image.sprite = sprite;
            var rect = image.rectTransform;
            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.sizeDelta = new Vector2(size, size);
            rect.anchoredPosition = Vector2.zero;
            return image;
        }

        private void Build()
        {
            _sprites = RadarSprites.Create();
            var backdrop = RuntimeUi.Panel("Backdrop", transform, _backdropColor);
            backdrop.sprite = _sprites.Circle;
            RuntimeUi.Stretch(backdrop.rectTransform);
            var ring = RuntimeUi.Panel("Ring", transform, _ringColor);
            ring.sprite = _sprites.Ring;
            RuntimeUi.Stretch(ring.rectTransform);
            _playerArrow = MakeIcon("PlayerArrow", _sprites.Arrow, UiPalette.Cooling, PlayerSize).rectTransform;
            _targetDot = MakeIcon("TargetDot", _sprites.Circle, _objectiveColor, DotSize).rectTransform;
            _rimArrow = MakeIcon("RimArrow", _sprites.Arrow, _objectiveColor, RimArrowSize).rectTransform;
            BuildLabel();
            HideTarget();
        }

        private void BuildLabel()
        {
            _distanceLabel = RuntimeUi.Label("Distance", transform, string.Empty, LabelFontSize);
            _distanceLabel.fontStyle = FontStyles.Bold;
            _distanceLabel.alignment = TextAlignmentOptions.Center;
            _distanceLabel.color = UiPalette.Normal;
            var rect = _distanceLabel.rectTransform;
            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.sizeDelta = new Vector2(LabelWidth, LabelHeight);
            rect.anchoredPosition = new Vector2(0f, LabelOffsetY);
        }

        private void UpdateMarkers(RadarSample sample)
        {
            _hasShownTarget = true;
            _targetDot.gameObject.SetActive(sample.IsInRange);
            _rimArrow.gameObject.SetActive(!sample.IsInRange);
            if (sample.IsInRange)
            {
                _targetDot.anchoredPosition = sample.NormalizedOffset * InnerRadius;
                return;
            }

            _rimArrow.anchoredPosition = sample.NormalizedOffset * RimRadius;
            _rimArrow.localRotation = Quaternion.Euler(0f, 0f, sample.RimAngleDegrees);
        }

        private void UpdateDistance(int meters)
        {
            if (!_distanceLabel.gameObject.activeSelf)
            {
                _distanceLabel.gameObject.SetActive(true);
            }

            if (meters == _lastMeters)
            {
                return;
            }

            _lastMeters = meters;
            _distanceLabel.SetText("{0}m", meters);
        }

        private void HideTarget()
        {
            if (!_hasShownTarget && !_distanceLabel.gameObject.activeSelf)
            {
                return;
            }

            _hasShownTarget = false;
            _lastMeters = -1;
            _targetDot.gameObject.SetActive(false);
            _rimArrow.gameObject.SetActive(false);
            _distanceLabel.gameObject.SetActive(false);
        }

        private void OnDestroy()
        {
            _sprites?.Dispose();
        }
    }
}
