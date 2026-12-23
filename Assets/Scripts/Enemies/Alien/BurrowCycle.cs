using System;

namespace ALS.Enemies
{
    public sealed class BurrowCycle
    {
        private readonly BurrowTuning _tuning;
        private float _timer;

        public BurrowCycle(BurrowTuning tuning)
        {
            _tuning = tuning;
        }

        public event Action Told;

        public BurrowPhase Phase { get; private set; }

        public bool IsBuried => Phase == BurrowPhase.Tunnel || Phase == BurrowPhase.Tell;

        public void Reset() => Enter(BurrowPhase.Tunnel);

        public bool Tick(float deltaTime, float distance)
        {
            _timer += deltaTime;
            switch (Phase)
            {
                case BurrowPhase.Tunnel when CanTell(distance):
                    Enter(BurrowPhase.Tell);
                    Told?.Invoke();
                    break;
                case BurrowPhase.Tell when _timer >= _tuning.TellSeconds:
                    Enter(BurrowPhase.Surfaced);
                    return distance <= _tuning.EruptRadius;
                case BurrowPhase.Surfaced when _timer >= _tuning.SurfacedSeconds:
                    Enter(BurrowPhase.Dive);
                    break;
                case BurrowPhase.Dive when _timer >= _tuning.DiveSeconds:
                    Enter(BurrowPhase.Tunnel);
                    break;
            }

            return false;
        }

        private bool CanTell(float distance)
        {
            var isUnderTarget = _timer >= _tuning.MinTunnelSeconds && distance <= _tuning.EruptRange;
            return isUnderTarget || _timer >= _tuning.MaxTunnelSeconds;
        }

        private void Enter(BurrowPhase phase)
        {
            Phase = phase;
            _timer = 0f;
        }
    }
}
