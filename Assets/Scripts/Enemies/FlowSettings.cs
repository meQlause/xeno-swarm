namespace ALS.Enemies
{
    public readonly struct FlowSettings
    {
        public FlowSettings(float baseRate, float rateGrowth, float maxRate, LimitSettings limits)
        {
            BaseRate = baseRate;
            RateGrowth = rateGrowth;
            MaxRate = maxRate;
            Limits = limits;
        }

        public float BaseRate { get; }

        public float RateGrowth { get; }

        public float MaxRate { get; }

        public LimitSettings Limits { get; }
    }
}
