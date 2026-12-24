using System.Collections.Generic;
using UnityEngine;

namespace ALS.UI
{
    public class RadarDots
    {
        private const float DotSize = 26f;
        private const float EdgeRadius = 92f;

        private static readonly Vector2 _middle = new Vector2(0.5f, 0.5f);
        private static readonly Color _color = new Color32(255, 84, 66, 255);

        private readonly List<RectTransform> _dots = new List<RectTransform>();
        private readonly Transform _parent;
        private readonly Sprite _sprite;
        private int _shown;

        public RadarDots(Transform parent, Sprite sprite)
        {
            _parent = parent;
            _sprite = sprite;
        }

        public void Render(IReadOnlyList<Vector3> places, RadarLens lens)
        {
            var used = 0;
            for (var index = 0; index < places.Count; index++)
            {
                var sample = lens.Project(places[index]);
                var place = sample.NormalizedOffset * RadarPin.DiscRadius;
                if (place.sqrMagnitude < EdgeRadius * EdgeRadius)
                {
                    DotAt(used).anchoredPosition = place;
                    used++;
                }
            }

            for (var index = used; index < _shown; index++)
            {
                _dots[index].gameObject.SetActive(false);
            }

            _shown = used;
        }

        private RectTransform DotAt(int index)
        {
            if (index == _dots.Count)
            {
                var image = RuntimeUi.Panel("AlienDot", _parent, _color);
                image.sprite = _sprite;
                RuntimeUi.Place(image.rectTransform, _middle, Vector2.one * DotSize, Vector2.zero);
                _dots.Add(image.rectTransform);
            }

            var dot = _dots[index];
            if (index >= _shown)
            {
                dot.gameObject.SetActive(true);
            }

            return dot;
        }
    }
}
