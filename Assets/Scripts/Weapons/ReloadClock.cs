namespace ALS.Weapons
{
    public class ReloadClock
    {
        private float _duration;

        public float SecondsLeft { get; private set; }

        public bool HasFinished { get; private set; }

        public bool IsRunning => SecondsLeft > 0f;

        public float Progress => IsRunning ? 1f - (SecondsLeft / _duration) : 0f;

        public void Start(float seconds)
        {
            _duration = seconds;
            SecondsLeft = seconds;
            HasFinished = false;
        }

        public void Cancel()
        {
            SecondsLeft = 0f;
            HasFinished = false;
        }

        public bool Advance(float deltaTime)
        {
            if (!IsRunning)
            {
                return false;
            }

            SecondsLeft -= deltaTime;
            if (IsRunning)
            {
                return false;
            }

            SecondsLeft = 0f;
            HasFinished = true;
            return true;
        }
    }
}
