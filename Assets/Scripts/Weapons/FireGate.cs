using System;

namespace ALS.Weapons
{
    public class FireGate
    {
        private readonly float _burstShots;
        private readonly float _tolerance;
        private float _credit;
        private float _lastSeconds;
        private bool _hasLast;

        public FireGate(float burstShots, float tolerance)
        {
            _burstShots = burstShots;
            _tolerance = tolerance;
            _credit = burstShots;
        }

        public bool TryAccept(float nowSeconds, float shotsPerSecond)
        {
            var elapsed = _hasLast ? nowSeconds - _lastSeconds : 0f;
            _lastSeconds = nowSeconds;
            _hasLast = true;
            _credit = Math.Min(_burstShots, _credit + (elapsed * shotsPerSecond * _tolerance));
            if (_credit < 1f)
            {
                return false;
            }

            _credit -= 1f;
            return true;
        }
    }
}
