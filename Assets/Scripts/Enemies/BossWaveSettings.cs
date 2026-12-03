namespace ALS.Enemies
{
    public readonly struct BossWaveSettings
    {
        public BossWaveSettings(int interval, int crawlerDivisor, HpSettings health)
        {
            Interval = interval;
            CrawlerDivisor = crawlerDivisor;
            Health = health;
        }

        public int Interval { get; }

        public int CrawlerDivisor { get; }

        public HpSettings Health { get; }
    }
}
