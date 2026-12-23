namespace ALS.Enemies
{
    public sealed class DisguiseRule
    {
        private readonly MimicTuning _tuning;
        private float _timer;

        public DisguiseRule(MimicTuning tuning)
        {
            _tuning = tuning;
        }

        public DisguisePhase Phase { get; private set; }

        public void Reset() => Enter(DisguisePhase.Hidden);

        public void Tick(float deltaTime, float distance, bool isAlarmed)
        {
            _timer += deltaTime;
            var isExposed = isAlarmed || distance <= _tuning.RevealDistance || _timer >= _tuning.PatienceSeconds;
            if (Phase == DisguisePhase.Hidden && isExposed)
            {
                Enter(DisguisePhase.Transforming);
            }
            else if (Phase == DisguisePhase.Transforming && _timer >= _tuning.TransformSeconds)
            {
                Enter(DisguisePhase.Revealed);
            }
        }

        private void Enter(DisguisePhase phase)
        {
            Phase = phase;
            _timer = 0f;
        }
    }
}
