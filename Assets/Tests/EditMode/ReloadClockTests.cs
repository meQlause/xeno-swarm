using ALS.Weapons;
using NUnit.Framework;

namespace ALS.Tests.EditMode
{
    public class ReloadClockTests
    {
        private const float Tolerance = 0.001f;

        [TestCase(1.5f)]
        [TestCase(3.2f)]
        public void CountsDownTheWholeReload(float seconds)
        {
            var clock = new ReloadClock();
            clock.Start(seconds);
            Assert.IsFalse(clock.Advance(seconds * 0.25f));
            Assert.IsTrue(clock.IsRunning);
            Assert.AreEqual(0.25f, clock.Progress, Tolerance);
            Assert.AreEqual(seconds * 0.75f, clock.SecondsLeft, Tolerance);
        }

        [Test]
        public void ReportsTheEndOnlyOnce()
        {
            var clock = new ReloadClock();
            clock.Start(1f);
            Assert.IsTrue(clock.Advance(1.2f));
            Assert.IsTrue(clock.HasFinished);
            Assert.IsFalse(clock.IsRunning);
            Assert.AreEqual(0f, clock.SecondsLeft);
            Assert.AreEqual(0f, clock.Progress);
            Assert.IsFalse(clock.Advance(1f));
        }

        [Test]
        public void CancelledReloadNeverCountsAsFinished()
        {
            var clock = new ReloadClock();
            clock.Start(2f);
            clock.Advance(1f);
            clock.Cancel();
            Assert.IsFalse(clock.IsRunning);
            Assert.IsFalse(clock.HasFinished);
            Assert.IsFalse(clock.Advance(5f));
        }

        [Test]
        public void NewReloadForgetsTheLastFinish()
        {
            var clock = new ReloadClock();
            clock.Start(1f);
            clock.Advance(1f);
            clock.Start(2f);
            Assert.IsFalse(clock.HasFinished);
            Assert.AreEqual(0f, clock.Progress, Tolerance);
        }

        [TestCase(2.25f, 3.2f, 0.703f)]
        [TestCase(2f, 1.6f, 1.25f)]
        [TestCase(0f, 2f, 1f)]
        [TestCase(2f, 0f, 1f)]
        public void WeaponClipStretchesToTheReload(float clipSeconds, float reloadSeconds, float expected)
        {
            Assert.AreEqual(expected, ReloadClipRules.Speed(clipSeconds, reloadSeconds), Tolerance);
        }

        [TestCase("Armature|Reload", true)]
        [TestCase("Reload", true)]
        [TestCase("Armature|Fire", false)]
        public void ReloadClipIsFoundByItsName(string clipName, bool expected)
        {
            Assert.AreEqual(expected, ReloadClipRules.IsReloadClip(clipName));
        }
    }
}
