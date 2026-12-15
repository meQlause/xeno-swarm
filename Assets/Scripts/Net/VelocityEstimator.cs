using UnityEngine;

namespace ALS.Net
{
    public class VelocityEstimator
    {
        private readonly float _smoothing;
        private Vector3 _last;
        private Vector3 _velocity;
        private bool _hasLast;

        public VelocityEstimator(float smoothing)
        {
            _smoothing = smoothing;
        }

        public Vector3 Step(Vector3 position, float deltaTime)
        {
            if (!_hasLast || deltaTime <= 0f)
            {
                (_last, _hasLast) = (position, true);
                return _velocity;
            }

            var raw = Vector3.ProjectOnPlane(position - _last, Vector3.up) / deltaTime;
            _last = position;
            _velocity = Vector3.Lerp(_velocity, raw, 1f - Mathf.Exp(-_smoothing * deltaTime));
            return _velocity;
        }
    }
}
