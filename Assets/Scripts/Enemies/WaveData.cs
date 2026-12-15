using UnityEngine;

namespace ALS.Enemies
{
    public class WaveData : ScriptableObject
    {
        [Header("Crawlers")]
        [SerializeField]
        private int _baseCount = 12;

        [SerializeField]
        private int _countPerWave = 6;

        [SerializeField]
        private int _extraPlayerPercent = 50;

        [SerializeField]
        private float _baseHp = 20f;

        [SerializeField]
        private float _hpGrowth = 0.15f;

        [SerializeField]
        private float _baseSpeed = 3.5f;

        [SerializeField]
        private float _speedGrowth = 0.02f;

        [SerializeField]
        private float _maxSpeed = 5.5f;

        [Header("Flow")]
        [SerializeField]
        private float _baseRate = 4f;

        [SerializeField]
        private float _rateGrowth = 0.5f;

        [SerializeField]
        private float _maxRate = 12f;

        [SerializeField]
        private int _aliveCap = 150;

        [SerializeField]
        private float _breakSeconds = 3f;

        [SerializeField]
        private float _telegraphSeconds = 1f;

        [Header("Burrows")]
        [SerializeField]
        private int _baseBurrows = 2;

        [SerializeField]
        private int _maxBurrows = 6;

        [SerializeField]
        private int _burrowWaveDivisor = 2;

        [Header("Boss")]
        [SerializeField]
        private int _bossInterval = 5;

        [SerializeField]
        private int _bossCrawlerDivisor = 2;

        [SerializeField]
        private float _bossBaseHp = 1500f;

        [SerializeField]
        private float _bossHpGrowth = 0.5f;

        public WaveSettings ToSettings()
        {
            var crawlers = new CrawlerSettings(
                new CountSettings(_baseCount, _countPerWave, _extraPlayerPercent),
                new HpSettings(_baseHp, _hpGrowth),
                new SpeedSettings(_baseSpeed, _speedGrowth, _maxSpeed)
            );
            var limits = new LimitSettings(_aliveCap, _breakSeconds, _telegraphSeconds);
            var flow = new FlowSettings(_baseRate, _rateGrowth, _maxRate, limits);
            var burrows = new BurrowSettings(_baseBurrows, _maxBurrows, _burrowWaveDivisor);
            var boss = new BossWaveSettings(
                _bossInterval,
                _bossCrawlerDivisor,
                new HpSettings(_bossBaseHp, _bossHpGrowth)
            );
            return new WaveSettings(crawlers, flow, burrows, boss);
        }
    }
}
