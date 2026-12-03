namespace ALS.Enemies
{
    public readonly struct CrawlerSettings
    {
        public CrawlerSettings(int baseCount, int countPerWave, HpSettings health, SpeedSettings speed)
        {
            BaseCount = baseCount;
            CountPerWave = countPerWave;
            Health = health;
            Speed = speed;
        }

        public int BaseCount { get; }

        public int CountPerWave { get; }

        public HpSettings Health { get; }

        public SpeedSettings Speed { get; }
    }
}
