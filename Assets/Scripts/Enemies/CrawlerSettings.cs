namespace ALS.Enemies
{
    public readonly struct CrawlerSettings
    {
        public CrawlerSettings(CountSettings count, HpSettings health, SpeedSettings speed)
        {
            Count = count;
            Health = health;
            Speed = speed;
        }

        public CountSettings Count { get; }

        public HpSettings Health { get; }

        public SpeedSettings Speed { get; }
    }
}
