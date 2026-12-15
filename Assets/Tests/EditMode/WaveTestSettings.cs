using ALS.Enemies;

namespace ALS.Tests.EditMode
{
    internal static class WaveTestSettings
    {
        public static WaveSettings Create(int aliveCap, int bossInterval)
        {
            var crawlers = new CrawlerSettings(
                new CountSettings(12, 6, 50),
                new HpSettings(20f, 0.15f),
                new SpeedSettings(3.5f, 0.02f, 5.5f)
            );
            var flow = new FlowSettings(4f, 0.5f, 12f, new LimitSettings(aliveCap, 3f, 1f));
            var boss = new BossWaveSettings(bossInterval, 2, new HpSettings(1500f, 0.5f));
            return new WaveSettings(crawlers, flow, new BurrowSettings(2, 6, 2), boss);
        }
    }
}
