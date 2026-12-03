using ALS.Game;
using NUnit.Framework;

namespace ALS.Tests.EditMode
{
    public class SessionStatsTests
    {
        [Test]
        public void StartsEmpty()
        {
            var stats = new SessionStats();

            Assert.AreEqual(0, stats.Wave);
            Assert.AreEqual(0, stats.Kills);
            Assert.AreEqual(0f, stats.Seconds);
        }

        [Test]
        public void CountsKillsWavesAndSeconds()
        {
            var stats = new SessionStats();

            stats.AddKill();
            stats.AddKill();
            stats.StartWave(3);
            stats.Tick(0.5f);
            stats.Tick(1f);

            Assert.AreEqual(2, stats.Kills);
            Assert.AreEqual(3, stats.Wave);
            Assert.AreEqual(1.5f, stats.Seconds, 0.0001f);
        }

        [TestCase(2, 5, 5)]
        [TestCase(9, 5, 9)]
        [TestCase(5, 5, 5)]
        [TestCase(0, 0, 0)]
        public void KeepsTheHigherWave(int saved, int reached, int expected)
        {
            var stats = new SessionStats();
            stats.StartWave(reached);

            Assert.AreEqual(expected, stats.BestWave(saved));
        }
    }
}
