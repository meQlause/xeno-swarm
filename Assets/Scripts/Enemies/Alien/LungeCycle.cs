using UnityEngine;

namespace ALS.Enemies
{
    public sealed class LungeCycle
    {
        private readonly LungeTuning _tuning;
        private float _timer;
        private bool _hasHit;

        public LungeCycle(LungeTuning tuning)
        {
            _tuning = tuning;
        }

        public LungePhase Phase { get; private set; }

        public Vector3 Velocity { get; private set; }

        public void Reset() => Enter(LungePhase.Prowl);

        public bool Tick(float deltaTime, Vector3 toTarget)
        {
            _timer += deltaTime;
            var distance = toTarget.magnitude;
            switch (Phase)
            {
                case LungePhase.Prowl when _timer >= _tuning.ProwlSeconds && distance <= _tuning.Range:
                    Enter(LungePhase.WindUp);
                    break;
                case LungePhase.WindUp when _timer >= _tuning.WindUpSeconds:
                    Launch(toTarget);
                    break;
                case LungePhase.Dash:
                    return Dash(distance);
                case LungePhase.Recover when _timer >= _tuning.RecoverSeconds:
                    Enter(LungePhase.Prowl);
                    break;
            }

            return false;
        }

        private void Launch(Vector3 toTarget)
        {
            Velocity = toTarget.normalized * _tuning.Speed;
            _hasHit = false;
            Enter(LungePhase.Dash);
        }

        private bool Dash(float distance)
        {
            var isHit = !_hasHit && distance <= _tuning.HitRadius;
            _hasHit |= isHit;
            if (_timer * _tuning.Speed >= _tuning.Distance)
            {
                Enter(LungePhase.Recover);
            }

            return isHit;
        }

        private void Enter(LungePhase phase)
        {
            Phase = phase;
            _timer = 0f;
        }
    }
}
