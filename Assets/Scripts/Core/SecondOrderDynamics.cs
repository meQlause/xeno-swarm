using UnityEngine;

namespace ALS.Core
{
    public class SecondOrderDynamics
    {
        private const float StabilityMargin = 1.1f;
        private const float MaxStep = 0.004f;
        private readonly float _k1;
        private readonly float _k2;
        private readonly float _k3;
        private readonly float _kickGain;
        private Vector3 _previousTarget;

        public SecondOrderDynamics(float frequency, float damping, float response, Vector3 initial)
        {
            var omega = 2f * Mathf.PI * frequency;
            _k1 = damping / (Mathf.PI * frequency);
            _k2 = 1f / (omega * omega);
            _k3 = response * damping / omega;
            _kickGain = omega / PeakPerUnitVelocity(damping);
            Snap(initial);
        }

        public Vector3 Value { get; private set; }

        public Vector3 Velocity { get; private set; }

        public void Snap(Vector3 value)
        {
            Value = value;
            Velocity = Vector3.zero;
            _previousTarget = value;
        }

        public void Kick(Vector3 peak)
        {
            Velocity += peak * _kickGain;
        }

        public Vector3 Update(float deltaTime, Vector3 target)
        {
            if (deltaTime <= 0f)
            {
                return Value;
            }

            var targetRate = (target - _previousTarget) / deltaTime;
            _previousTarget = target;
            var steps = Mathf.CeilToInt(deltaTime / MaxStep);
            var step = deltaTime / steps;
            for (var index = 0; index < steps; index++)
            {
                Integrate(step, target, targetRate);
            }

            return Value;
        }

        private static float PeakPerUnitVelocity(float damping)
        {
            if (damping >= 1f)
            {
                return Mathf.Exp(-1f);
            }

            var damped = Mathf.Sqrt(1f - (damping * damping));
            return Mathf.Exp(-damping * Mathf.Atan2(damped, damping) / damped);
        }

        private void Integrate(float step, Vector3 target, Vector3 targetRate)
        {
            var stableK2 = Mathf.Max(_k2, StabilityMargin * ((step * step / 4f) + (step * _k1 / 2f)));
            Value += step * Velocity;
            Velocity += step * (target + (_k3 * targetRate) - Value - (_k1 * Velocity)) / stableK2;
        }
    }
}
