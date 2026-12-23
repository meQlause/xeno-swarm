using UnityEngine;

namespace ALS.Enemies
{
    public sealed class NoiseBoard
    {
        private const int Capacity = 16;

        private readonly Noise[] _noises = new Noise[Capacity];
        private int _next;

        public void Emit(Vector3 point, float radius, float seconds)
        {
            _noises[_next] = new Noise(point, radius, seconds);
            _next = (_next + 1) % Capacity;
        }

        public void Tick(float deltaTime)
        {
            for (var index = 0; index < Capacity; index++)
            {
                _noises[index].Remaining -= deltaTime;
            }
        }

        public bool TryHear(Vector3 listener, out Vector3 point)
        {
            point = default;
            var best = float.MaxValue;
            for (var index = 0; index < Capacity; index++)
            {
                var noise = _noises[index];
                var offset = noise.Point - listener;
                offset.y = 0f;
                var distance = offset.sqrMagnitude;
                if (noise.Remaining > 0f && distance <= noise.Radius * noise.Radius && distance < best)
                {
                    best = distance;
                    point = noise.Point;
                }
            }

            return best < float.MaxValue;
        }

        private struct Noise
        {
            public Noise(Vector3 point, float radius, float seconds)
            {
                Point = point;
                Radius = radius;
                Remaining = seconds;
            }

            public Vector3 Point { get; }

            public float Radius { get; }

            public float Remaining { get; set; }
        }
    }
}
