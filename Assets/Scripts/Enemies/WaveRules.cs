using UnityEngine;

namespace ALS.Enemies
{
    public class WaveRules
    {
        private const int PercentBase = 100;
        private readonly WaveSettings _settings;

        public WaveRules(WaveSettings settings)
        {
            _settings = settings;
        }

        public int AliveCap => _settings.Flow.Limits.AliveCap;

        public float TelegraphSeconds => _settings.Flow.Limits.TelegraphSeconds;

        public bool IsBossWave(int wave)
        {
            return wave % _settings.Boss.Interval == 0;
        }

        public int BossIndex(int wave)
        {
            return wave / _settings.Boss.Interval;
        }

        public int CrawlerCount(int wave, int playerCount)
        {
            var crawlers = _settings.Crawlers.Count;
            var count = crawlers.BaseCount + (crawlers.CountPerWave * (wave - 1));
            var extraPlayers = Mathf.Max(0, playerCount - 1);
            count += count * crawlers.ExtraPlayerPercent * extraPlayers / PercentBase;
            return IsBossWave(wave) ? count / _settings.Boss.CrawlerDivisor : count;
        }

        public float SpawnRate(int wave)
        {
            var flow = _settings.Flow;
            return Mathf.Min(flow.BaseRate + (flow.RateGrowth * (wave - 1)), flow.MaxRate);
        }

        public int ActiveBurrows(int wave)
        {
            var burrows = _settings.Burrows;
            return Mathf.Min(burrows.MaxCount, burrows.BaseCount + (wave / burrows.WaveDivisor));
        }

        public float CrawlerHp(int wave)
        {
            return Scale(_settings.Crawlers.Health, wave - 1);
        }

        public float CrawlerSpeed(int wave)
        {
            var speed = _settings.Crawlers.Speed;
            return Mathf.Min(speed.BaseSpeed * (1f + (speed.Growth * (wave - 1))), speed.MaxSpeed);
        }

        public float BossHp(int wave)
        {
            return Scale(_settings.Boss.Health, BossIndex(wave) - 1);
        }

        private static float Scale(HpSettings hp, int steps)
        {
            return hp.BaseHp * (1f + (hp.Growth * steps));
        }
    }
}
