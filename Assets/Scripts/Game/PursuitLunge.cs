namespace ALS.Game
{
    public sealed class PursuitLunge
    {
        private readonly PursuitTuning _tuning;
        private float _tell;
        private float _cooldown;

        public PursuitLunge(PursuitTuning tuning)
        {
            _tuning = tuning;
        }

        public bool IsTelling => _tell > 0f;

        public void Reset()
        {
            _tell = 0f;
            _cooldown = 0f;
        }

        public bool TryBegin(float gap)
        {
            if (IsTelling || _cooldown > 0f || gap >= _tuning.LungeGap)
            {
                return false;
            }

            _tell = _tuning.LungeTellSeconds;
            _cooldown = _tuning.LungeCooldownSeconds;
            return true;
        }

        public bool Tick(float deltaTime)
        {
            _cooldown -= deltaTime;
            if (!IsTelling)
            {
                return false;
            }

            _tell -= deltaTime;
            return !IsTelling;
        }
    }
}
