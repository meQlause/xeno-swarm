namespace ALS.Progression
{
    public class PickTimer
    {
        private readonly float _timeoutSeconds;
        private float _secondsLeft;
        private bool _isRunning;

        public PickTimer(float timeoutSeconds)
        {
            _timeoutSeconds = timeoutSeconds;
        }

        public void Start()
        {
            _secondsLeft = _timeoutSeconds;
            _isRunning = _timeoutSeconds > 0f;
        }

        public void Stop() => _isRunning = false;

        public bool Tick(float deltaTime)
        {
            if (!_isRunning)
            {
                return false;
            }

            _secondsLeft -= deltaTime;
            if (_secondsLeft > 0f)
            {
                return false;
            }

            _isRunning = false;
            return true;
        }
    }
}
