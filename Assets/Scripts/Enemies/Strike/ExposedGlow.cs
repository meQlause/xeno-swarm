using ALS.Core;
using UnityEngine;

namespace ALS.Enemies
{
    internal sealed class ExposedGlow
    {
        private readonly BossMarkers _markers;
        private Material _material;
        private float _radius;
        private float _secondsLeft;

        internal ExposedGlow(BossMarkers markers)
        {
            _markers = markers;
        }

        internal void Dress(Material material, float radius)
        {
            _material = material;
            _radius = radius;
        }

        internal void Open(float seconds) => _secondsLeft = Mathf.Max(_secondsLeft, seconds);

        internal void Close()
        {
            _secondsLeft = 0f;
            _markers.Clear();
        }

        internal void Tick(float deltaTime, Vector3 position)
        {
            _secondsLeft -= deltaTime;
            if (_secondsLeft <= 0f || _material == null)
            {
                _markers.Clear();
                return;
            }

            var size = new Vector2(0f, _radius);
            _markers.Show(new BossArea(BossShape.Circle, position, Vector3.forward, size), _material);
        }
    }
}
