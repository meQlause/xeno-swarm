using System;

namespace ALS.Map
{
    public class ZoneTimer
    {
        private readonly bool _isPermanent;
        private float _remaining;

        public ZoneTimer(float seconds)
        {
            _isPermanent = seconds <= 0f;
            _remaining = seconds;
        }

        public bool IsActive => _isPermanent || _remaining > 0f;

        public void Tick(float deltaTime)
        {
            _remaining = Math.Max(0f, _remaining - deltaTime);
        }
    }
}
