namespace ALS.Map
{
    public class Fuse
    {
        private readonly float _delay;
        private float _remaining;
        private bool _isArmed;
        private bool _hasFired;

        public Fuse(float delay)
        {
            _delay = delay;
        }

        public void Arm()
        {
            if (_isArmed)
            {
                return;
            }

            _isArmed = true;
            _remaining = _delay;
        }

        public bool Tick(float deltaTime)
        {
            if (!_isArmed || _hasFired)
            {
                return false;
            }

            _remaining -= deltaTime;
            _hasFired = _remaining <= 0f;
            return _hasFired;
        }
    }
}
