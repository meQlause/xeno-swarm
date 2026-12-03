namespace ALS.Enemies
{
    public readonly struct LimitSettings
    {
        public LimitSettings(int aliveCap, float breakSeconds, float telegraphSeconds)
        {
            AliveCap = aliveCap;
            BreakSeconds = breakSeconds;
            TelegraphSeconds = telegraphSeconds;
        }

        public int AliveCap { get; }

        public float BreakSeconds { get; }

        public float TelegraphSeconds { get; }
    }
}
