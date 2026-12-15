using ALS.Enemies;
using NUnit.Framework;

namespace ALS.Tests.EditMode
{
    public class WaveRulesTests
    {
        private readonly WaveRules _rules = new WaveRules(WaveTestSettings.Create(150, 5));

        [TestCase(1, 12)]
        [TestCase(2, 18)]
        [TestCase(4, 30)]
        [TestCase(5, 18)]
        [TestCase(10, 33)]
        public void CrawlerCountFollowsFormulaAndHalvesOnBossWaves(int wave, int expected)
        {
            Assert.AreEqual(expected, _rules.CrawlerCount(wave, 1));
        }

        [TestCase(1, 0, 12)]
        [TestCase(1, 2, 18)]
        [TestCase(2, 2, 27)]
        [TestCase(5, 2, 27)]
        [TestCase(10, 2, 49)]
        public void SecondPlayerAddsHalfTheCrawlers(int wave, int players, int expected)
        {
            Assert.AreEqual(expected, _rules.CrawlerCount(wave, players));
        }

        [Test]
        public void ExtraPlayersNeverRaiseTheAliveCap()
        {
            Assert.AreEqual(150, _rules.AliveCap);
        }

        [TestCase(1, 4f)]
        [TestCase(2, 4.5f)]
        [TestCase(5, 6f)]
        [TestCase(10, 8.5f)]
        [TestCase(20, 12f)]
        public void SpawnRateGrowsThenCaps(int wave, float expected)
        {
            Assert.AreEqual(expected, _rules.SpawnRate(wave), 0.0001f);
        }

        [TestCase(1, 2)]
        [TestCase(2, 3)]
        [TestCase(5, 4)]
        [TestCase(10, 6)]
        [TestCase(30, 6)]
        public void ActiveBurrowsUseIntegerDivisionAndCap(int wave, int expected)
        {
            Assert.AreEqual(expected, _rules.ActiveBurrows(wave));
        }

        [TestCase(1, 20f)]
        [TestCase(2, 23f)]
        [TestCase(5, 32f)]
        [TestCase(10, 47f)]
        public void CrawlerHpScalesLinearly(int wave, float expected)
        {
            Assert.AreEqual(expected, _rules.CrawlerHp(wave), 0.001f);
        }

        [TestCase(1, 3.5f)]
        [TestCase(2, 3.57f)]
        [TestCase(10, 4.13f)]
        [TestCase(40, 5.5f)]
        public void CrawlerSpeedScalesThenCaps(int wave, float expected)
        {
            Assert.AreEqual(expected, _rules.CrawlerSpeed(wave), 0.001f);
        }

        [TestCase(1, false, 0)]
        [TestCase(4, false, 0)]
        [TestCase(5, true, 1)]
        [TestCase(10, true, 2)]
        public void BossWaveHappensEveryFifthWave(int wave, bool isBoss, int bossIndex)
        {
            Assert.AreEqual(isBoss, _rules.IsBossWave(wave));
            Assert.AreEqual(bossIndex, _rules.BossIndex(wave));
        }

        [TestCase(5, 1500f)]
        [TestCase(10, 2250f)]
        [TestCase(15, 3000f)]
        public void BossHpScalesWithBossIndex(int wave, float expected)
        {
            Assert.AreEqual(expected, _rules.BossHp(wave), 0.001f);
        }
    }
}
