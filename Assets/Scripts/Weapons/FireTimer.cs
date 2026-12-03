using System;

namespace ALS.Weapons
{
    public class FireTimer
    {
        private float _interval;
        private float _cooldown;

        public FireTimer(float shotsPerSecond)
        {
            SetRate(shotsPerSecond);
        }

        public void SetRate(float shotsPerSecond)
        {
            _interval = 1f / shotsPerSecond;
        }

        public bool TryFire(float deltaTime, bool isHeld)
        {
            _cooldown -= deltaTime;
            if (!isHeld)
            {
                _cooldown = Math.Max(0f, _cooldown);
                return false;
            }

            if (_cooldown > 0f)
            {
                return false;
            }

            _cooldown += _interval;
            return true;
        }
    }
}
