namespace ALS.Streaming
{
    public sealed class RetryBackoff
    {
        private readonly float _delaySeconds;
        private readonly int _maxTries;
        private int _failures;
        private float _nextTime;

        public RetryBackoff(float delaySeconds, int maxTries)
        {
            _delaySeconds = delaySeconds;
            _maxTries = maxTries;
        }

        public bool IsGivenUp => _failures >= _maxTries;

        public bool IsReady(float now)
        {
            return !IsGivenUp && now >= _nextTime;
        }

        public void Fail(float now)
        {
            _failures++;
            _nextTime = now + _delaySeconds;
        }

        public void Succeed()
        {
            _failures = 0;
            _nextTime = 0f;
        }
    }
}
