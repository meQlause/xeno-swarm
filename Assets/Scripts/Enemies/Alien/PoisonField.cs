using System.Collections.Generic;
using UnityEngine;

namespace ALS.Enemies
{
    public sealed class PoisonField
    {
        private readonly SporeTuning _tuning;
        private readonly List<(Vector3 Center, float Remaining)> _clouds = new List<(Vector3, float)>();
        private float _tickTimer;

        public PoisonField(SporeTuning tuning)
        {
            _tuning = tuning;
        }

        public int Count => _clouds.Count;

        public void Release(Vector3 center) => _clouds.Add((center, _tuning.Seconds));

        public void Clear() => _clouds.Clear();

        public bool Tick(float deltaTime)
        {
            for (var index = _clouds.Count - 1; index >= 0; index--)
            {
                var cloud = _clouds[index];
                cloud.Remaining -= deltaTime;
                _clouds[index] = cloud;
                if (cloud.Remaining <= 0f)
                {
                    _clouds.RemoveAt(index);
                }
            }

            _tickTimer += deltaTime;
            if (_tickTimer < _tuning.TickSeconds)
            {
                return false;
            }

            _tickTimer = 0f;
            return _clouds.Count > 0;
        }

        public bool Covers(Vector3 position)
        {
            for (var index = 0; index < _clouds.Count; index++)
            {
                var offset = _clouds[index].Center - position;
                offset.y = 0f;
                if (offset.sqrMagnitude <= _tuning.Radius * _tuning.Radius)
                {
                    return true;
                }
            }

            return false;
        }
    }
}
