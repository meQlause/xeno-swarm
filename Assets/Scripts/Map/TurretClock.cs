using System;

namespace ALS.Map
{
    public class TurretClock
    {
        private readonly float _seconds;
        private readonly DamageTicker _ticker;
        private float _remaining;

        public TurretClock(float seconds, float shotInterval)
        {
            _seconds = seconds;
            _ticker = new DamageTicker(shotInterval);
        }

        public bool IsOnline => _remaining > 0f;

        public void Start()
        {
            _remaining = _seconds;
        }

        public int Tick(float deltaTime)
        {
            if (!IsOnline)
            {
                return 0;
            }

            var step = Math.Min(deltaTime, _remaining);
            _remaining -= step;
            return _ticker.Advance(step);
        }
    }
}
