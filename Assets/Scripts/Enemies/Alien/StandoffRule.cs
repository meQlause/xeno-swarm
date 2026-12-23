namespace ALS.Enemies
{
    public sealed class StandoffRule
    {
        private readonly StandoffTuning _tuning;
        private float _timer;

        public StandoffRule(StandoffTuning tuning)
        {
            _tuning = tuning;
            Reset();
        }

        public bool IsRetreating { get; private set; }

        public void Reset()
        {
            IsRetreating = false;
            _timer = _tuning.StandSeconds;
        }

        public bool Tick(float deltaTime, float distance)
        {
            _timer += deltaTime;
            if (IsRetreating && (distance >= _tuning.SafeDistance || _timer >= _tuning.RetreatSeconds))
            {
                Enter(false);
            }
            else if (!IsRetreating && distance <= _tuning.RetreatDistance && _timer >= _tuning.StandSeconds)
            {
                Enter(true);
            }

            return IsRetreating;
        }

        private void Enter(bool isRetreating)
        {
            IsRetreating = isRetreating;
            _timer = 0f;
        }
    }
}
