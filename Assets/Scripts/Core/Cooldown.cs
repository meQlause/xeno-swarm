using System;

namespace ALS.Core
{
    public class Cooldown
    {
        private float _total;
        private float _remaining;

        public bool IsReady => _remaining <= 0f;

        public float Fill => _total <= 0f ? 0f : Math.Clamp(_remaining / _total, 0f, 1f);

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
