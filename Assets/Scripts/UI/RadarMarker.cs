using UnityEngine;

namespace ALS.UI
{
    public class RadarMarker
    {
        private const float DotSize = 12f;
        private const float RimArrowSize = 16f;
        private const float InnerRadius = 42f;
        private const float RimRadius = 52f;

        private static readonly Vector2 _center = new Vector2(0.5f, 0.5f);

        private readonly RectTransform _dot;
        private readonly RectTransform _rimArrow;

        public RadarMarker(Transform parent, RadarSprites sprites, Color color)
        {
            _dot = Build("TeammateDot", parent, sprites.Circle, color);
            _dot.sizeDelta = Vector2.one * DotSize;
            _rimArrow = Build("TeammateRim", parent, sprites.Arrow, color);
            _rimArrow.sizeDelta = Vector2.one * RimArrowSize;
            Set(RadarSample.None);
        }

        public void Set(RadarSample sample)
        {
            _dot.gameObject.SetActive(sample.HasTarget && sample.IsInRange);
            _rimArrow.gameObject.SetActive(sample.HasTarget && !sample.IsInRange);
            if (!sample.HasTarget)
            {
                return;
            }

            if (sample.IsInRange)
            {
                _dot.anchoredPosition = sample.NormalizedOffset * InnerRadius;
                return;
            }

            _rimArrow.anchoredPosition = sample.NormalizedOffset * RimRadius;
            _rimArrow.localRotation = Quaternion.Euler(0f, 0f, sample.RimAngleDegrees);
        }

        private static RectTransform Build(string name, Transform parent, Sprite sprite, Color color)
        {
            var image = RuntimeUi.Panel(name, parent, color);
            image.sprite = sprite;
            var rect = image.rectTransform;
            rect.anchorMin = _center;
            rect.anchorMax = _center;
            rect.pivot = _center;
            return rect;
        }
    }
}
