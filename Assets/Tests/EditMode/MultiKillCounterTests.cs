using ALS.Audio;
using NUnit.Framework;

namespace ALS.Tests.EditMode
{
    public class MultiKillCounterTests
    {
        private MultiKillCounter _counter;

        [SetUp]
        public void SetUp()
        {
            _counter = new MultiKillCounter(MultiKillSettings.Default);
        }

        [Test]
        public void DefaultsAreFiveKillsInThreeTenthsOfASecond()
        {
            Assert.AreEqual(5, MultiKillSettings.Default.Kills);
            Assert.AreEqual(0.3f, MultiKillSettings.Default.Window, 0.0001f);
        }

        [Test]
        public void FiveFastKillsReportOnTheFifth()
        {
            Assert.AreEqual(5, KillsUntilReport(10f, 0.05f, 5));
        }

        [Test]
        public void SlowKillsNeverReport()
        {
            Assert.AreEqual(0, KillsUntilReport(0f, 0.1f, 40));
        }

        [Test]
        public void ABurstFiresOnlyOnce()
        {
            Assert.AreEqual(5, KillsUntilReport(0f, 0.01f, 5));
            Assert.IsFalse(_counter.RegisterKill(0.06f));
            Assert.IsFalse(_counter.RegisterKill(0.07f));
        }

        [Test]
        public void NextBurstFiresAgain()
        {
            KillsUntilReport(0f, 0.01f, 5);
            Assert.AreEqual(5, KillsUntilReport(5f, 0.01f, 5));
        }

        [Test]
        public void CustomSettingsAreUsed()
        {
            var counter = new MultiKillCounter(new MultiKillSettings(2, 1f));
            Assert.IsFalse(counter.RegisterKill(0f));
            Assert.IsTrue(counter.RegisterKill(0.9f));
        }

        private int KillsUntilReport(float start, float step, int max)
        {
            for (var kill = 1; kill <= max; kill++)
            {
                if (_counter.RegisterKill(start + (step * (kill - 1))))
                {
                    return kill;
                }
            }

            return 0;
        }
    }
}
