using System;

namespace ALS.Core
{
    public class Cooldown
    {
        private float _total;
        private float _remaining;

        public bool IsReady => _remaining <= 0f;

        public AbilityCharge Charge => new AbilityCharge(_remaining, _total, 0);

        public void Start(float seconds)
        {
            _total = seconds;
            _remaining = seconds;
        }

        public void Tick(float deltaTime)
        {
            Reduce(deltaTime);
        }

        public void Reduce(float seconds)
        {
            _remaining = Math.Max(0f, _remaining - seconds);
        }
    }
}
