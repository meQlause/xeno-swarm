namespace ALS.Enemies
{
    public readonly struct WaveSettings
    {
        public WaveSettings(CrawlerSettings crawlers, FlowSettings flow, BurrowSettings burrows, BossWaveSettings boss)
        {
            Crawlers = crawlers;
            Flow = flow;
            Burrows = burrows;
            Boss = boss;
        }

        public CrawlerSettings Crawlers { get; }

        public FlowSettings Flow { get; }

        public BurrowSettings Burrows { get; }

        public BossWaveSettings Boss { get; }
    }
}
