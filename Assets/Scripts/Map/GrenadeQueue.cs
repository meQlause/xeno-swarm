using UnityEngine;

namespace ALS.Map
{
    public class GrenadeQueue
    {
        private readonly Vector3[] _targets;
        private readonly float[] _remaining;
        private readonly float _fuseSeconds;

        public GrenadeQueue(int capacity, float fuseSeconds)
        {
            _targets = new Vector3[capacity];
            _remaining = new float[capacity];
            _fuseSeconds = fuseSeconds;
        }

        public bool TryThrow(Vector3 target)
        {
            for (var index = 0; index < _remaining.Length; index++)
            {
                if (_remaining[index] <= 0f)
                {
                    _targets[index] = target;
                    _remaining[index] = _fuseSeconds;
                    return true;
                }
            }

            return false;
        }

        public bool TryDetonate(float deltaTime, out Vector3 target)
        {
            for (var index = 0; index < _remaining.Length; index++)
            {
                if (_remaining[index] <= 0f)
                {
                    continue;
                }

                _remaining[index] -= deltaTime;
                if (_remaining[index] <= 0f)
                {
                    target = _targets[index];
                    return true;
                }
            }

            target = default;
            return false;
        }
    }
}
