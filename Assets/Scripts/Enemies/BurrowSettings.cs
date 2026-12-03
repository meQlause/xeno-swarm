namespace ALS.Enemies
{
    public readonly struct BurrowSettings
    {
        public BurrowSettings(int baseCount, int maxCount, int waveDivisor)
        {
            BaseCount = baseCount;
            MaxCount = maxCount;
            WaveDivisor = waveDivisor;
        }

        public int BaseCount { get; }

        public int MaxCount { get; }

        public int WaveDivisor { get; }
    }
}
