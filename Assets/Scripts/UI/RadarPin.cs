using UnityEngine;

namespace ALS.UI
{
    public class RadarPin
    {
        public const float DiscRadius = 104f;

        private const float IconSize = 46f;
        private const float RimRadius = 78f;
        private const float PointerSize = 26f;
        private const float PointerReach = 27f;

        private static readonly Vector2 _middle = new Vector2(0.5f, 0.5f);

        private readonly RectTransform _icon;
        private readonly RectTransform _pointer;

        public RadarPin(Transform parent, RadarSprites shapes, MapIcons icons, MapIconKind kind)
        {
            var pointer = RuntimeUi.Panel(kind + "Pointer", parent, MapIcons.ColorOf(kind));
            pointer.sprite = shapes.Arrow;
            _pointer = pointer.rectTransform;
            RuntimeUi.Place(_pointer, _middle, Vector2.one * PointerSize, Vector2.zero);
            var icon = RuntimeUi.Panel(kind + "Pin", parent, MapIcons.ColorOf(kind));
            icon.sprite = icons.SpriteOf(kind);
            _icon = icon.rectTransform;
            RuntimeUi.Place(_icon, _middle, Vector2.one * IconSize, Vector2.zero);
            Set(RadarSample.None);
        }

        public void Set(RadarSample sample)
        {
            var place = sample.NormalizedOffset * DiscRadius;
            var isBeyond = !sample.IsInRange || place.sqrMagnitude > RimRadius * RimRadius;
            Show(_icon, sample.HasTarget);
            Show(_pointer, sample.HasTarget && isBeyond);
            if (!sample.HasTarget)
            {
                return;
            }

            _icon.anchoredPosition = Vector2.ClampMagnitude(place, RimRadius);
            if (!isBeyond)
            {
                return;
            }

            _pointer.anchoredPosition = sample.NormalizedOffset.normalized * (RimRadius + PointerReach);
            _pointer.localRotation = Quaternion.Euler(0f, 0f, sample.RimAngleDegrees);
        }

        private static void Show(RectTransform part, bool isShown)
        {
            if (part.gameObject.activeSelf != isShown)
            {
                part.gameObject.SetActive(isShown);
            }
        }
    }
}
