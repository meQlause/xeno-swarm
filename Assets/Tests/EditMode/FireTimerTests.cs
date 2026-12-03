using ALS.Weapons;
using NUnit.Framework;

namespace ALS.Tests.EditMode
{
    public class FireTimerTests
    {
        [Test]
        public void FiresImmediatelyWhenHeld()
        {
            Assert.IsTrue(new FireTimer(8f).TryFire(0f, true));
        }

        [Test]
        public void DoesNotFireWhenNotHeld()
        {
            Assert.IsFalse(new FireTimer(8f).TryFire(1f, false));
        }

        [Test]
        public void WaitsForInterval()
        {
            var timer = new FireTimer(10f);
            timer.TryFire(0f, true);
            Assert.IsFalse(timer.TryFire(0.05f, true));
            Assert.IsTrue(timer.TryFire(0.05f, true));
        }

        [Test]
        public void ShotsPerSecondMatchesRate()
        {
            var timer = new FireTimer(8f);
            var shots = 0;
            for (var frame = 0; frame < 120; frame++)
            {
                shots += timer.TryFire(1f / 60f, true) ? 1 : 0;
            }

            Assert.AreEqual(16, shots);
        }

        [Test]
        public void SetRateChangesInterval()
        {
            var timer = new FireTimer(10f);
            timer.TryFire(0f, true);
            timer.SetRate(20f);
            Assert.IsFalse(timer.TryFire(0.04f, true));
            Assert.IsTrue(timer.TryFire(0.07f, true));
            Assert.IsTrue(timer.TryFire(0.05f, true));
        }
    }
}
