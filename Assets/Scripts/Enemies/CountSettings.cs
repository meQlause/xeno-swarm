namespace ALS.Enemies
{
    public readonly struct CountSettings
    {
        public CountSettings(int baseCount, int countPerWave, int extraPlayerPercent)
        {
            BaseCount = baseCount;
            CountPerWave = countPerWave;
            ExtraPlayerPercent = extraPlayerPercent;
        }

        public int BaseCount { get; }

        public int CountPerWave { get; }

        public int ExtraPlayerPercent { get; }
    }
}
