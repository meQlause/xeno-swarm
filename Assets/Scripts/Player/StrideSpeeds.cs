using UnityEngine;

namespace ALS.Player
{
    public readonly struct StrideSpeeds
    {
        private readonly float _forward;
        private readonly float _backward;
        private readonly float _sideways;

        public StrideSpeeds(float forward, float backward, float sideways)
        {
            _forward = forward;
            _backward = backward;
            _sideways = sideways;
        }

        public float Along(Vector3 localVelocity)
        {
            var heading = localVelocity.normalized;
            var straight = heading.z < 0f ? _backward : _forward;
            return Mathf.Lerp(straight, _sideways, heading.x * heading.x);
        }
    }
}
