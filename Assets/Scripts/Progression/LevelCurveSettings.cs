namespace ALS.Progression
{
    public readonly struct LevelCurveSettings
    {
        public LevelCurveSettings(float baseXp, float exponent)
        {
            BaseXp = baseXp;
            Exponent = exponent;
        }

        public float BaseXp { get; }

        public float Exponent { get; }
    }
}
