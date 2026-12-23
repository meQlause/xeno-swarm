using UnityEngine;

namespace ALS.Player
{
    public class GlideGate
    {
        private readonly GlideData _data;
        private float _slowSeconds;

        public GlideGate(GlideData data)
        {
            _data = data;
        }

        public bool IsGliding { get; private set; }

        public void Step(Vector3 localVelocity, float deltaTime)
        {
            var speed = localVelocity.magnitude;
            var angle = Vector3.Angle(Vector3.forward, localVelocity);
            if (!IsGliding)
            {
                _slowSeconds = 0f;
                IsGliding = speed >= _data.EnterSpeed && angle >= _data.EnterAngle;
                return;
            }

            var isSlow = speed < _data.ExitSpeed;
            _slowSeconds = isSlow ? _slowSeconds + deltaTime : 0f;
            IsGliding = isSlow ? _slowSeconds < _data.SlowHoldSeconds : angle > _data.ExitAngle;
        }

        public void Ground()
        {
            IsGliding = false;
        }
    }
}
