using UnityEngine;

namespace ALS.Core
{
    public readonly struct MapFrame
    {
        private const float Margin = 1.06f;

        private readonly Vector2 _center;
        private readonly float _size;
        private readonly float _yaw;

        private MapFrame(Vector2 center, float size, float yaw)
        {
            _center = center;
            _size = size;
            _yaw = yaw;
        }

        public static MapFrame Fit(Rect bounds, float cameraYaw)
        {
            var radians = cameraYaw * Mathf.Deg2Rad;
            var cos = Mathf.Abs(Mathf.Cos(radians));
            var sin = Mathf.Abs(Mathf.Sin(radians));
            var wide = (bounds.width * cos) + (bounds.height * sin);
            var tall = (bounds.width * sin) + (bounds.height * cos);
            return new MapFrame(bounds.center, Mathf.Max(wide, tall) * Margin, cameraYaw);
        }

        public Vector2 ToMap(Vector2 world)
        {
            var turned = Turn(world - _center, _yaw);
            return (turned / _size) + (Vector2.one * 0.5f);
        }

        public Vector2 ToWorld(Vector2 spot) => _center + Turn((spot - (Vector2.one * 0.5f)) * _size, -_yaw);

        private static Vector2 Turn(Vector2 offset, float degrees)
        {
            var radians = degrees * Mathf.Deg2Rad;
            var cos = Mathf.Cos(radians);
            var sin = Mathf.Sin(radians);
            return new Vector2((offset.x * cos) - (offset.y * sin), (offset.x * sin) + (offset.y * cos));
        }
    }
}
