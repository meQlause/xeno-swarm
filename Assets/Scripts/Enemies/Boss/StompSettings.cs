namespace ALS.Enemies
{
    public readonly struct StompSettings
    {
        public StompSettings(float range, float telegraph, float recovery, float cooldown)
        {
            Range = range;
            Telegraph = telegraph;
            Recovery = recovery;
            Cooldown = cooldown;
        }

        public float Range { get; }

        public float Telegraph { get; }

        public float Recovery { get; }

        public float Cooldown { get; }
    }
}
