namespace ALS.Enemies
{
    public readonly struct BossTiming
    {
        public BossTiming(float telegraph, float strike, float recovery, float cooldown)
        {
            Telegraph = telegraph;
            Strike = strike;
            Recovery = recovery;
            Cooldown = cooldown;
        }

        public float Telegraph { get; }

        public float Strike { get; }

        public float Recovery { get; }

        public float Cooldown { get; }
    }
}
