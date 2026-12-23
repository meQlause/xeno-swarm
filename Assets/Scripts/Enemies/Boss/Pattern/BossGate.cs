namespace ALS.Enemies
{
    public readonly struct BossGate
    {
        private readonly float _range;
        private readonly float _fromHealth;
        private readonly float _toHealth;

        public BossGate(float range, float fromHealth, float toHealth)
        {
            _range = range;
            _fromHealth = fromHealth;
            _toHealth = toHealth;
        }

        public bool IsOpen(float distance, float healthShare)
        {
            return distance <= _range && healthShare <= _fromHealth && healthShare > _toHealth;
        }
    }
}
