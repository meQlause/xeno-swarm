using ALS.Progression;
using NUnit.Framework;

namespace ALS.Tests.EditMode
{
    public class PickTimerTests
    {
        [Test]
        public void NeverExpiresBeforeStart()
        {
            Assert.IsFalse(new PickTimer(5f).Tick(100f));
        }

        [Test]
        public void ExpiresOnceAfterTheTimeout()
        {
            var timer = new PickTimer(5f);
            timer.Start();
            Assert.IsFalse(timer.Tick(4f));
            Assert.IsTrue(timer.Tick(1f));
            Assert.IsFalse(timer.Tick(1f));
        }

        [Test]
        public void StopCancelsTheExpiry()
        {
            var timer = new PickTimer(5f);
            timer.Start();
            timer.Stop();
            Assert.IsFalse(timer.Tick(10f));
        }

        [Test]
        public void StartAgainRestartsTheCountdown()
        {
            var timer = new PickTimer(5f);
            timer.Start();
            timer.Tick(4f);
            timer.Start();
            Assert.IsFalse(timer.Tick(4f));
        }

        [Test]
        public void ZeroTimeoutDisablesTheTimer()
        {
            var timer = new PickTimer(0f);
            timer.Start();
            Assert.IsFalse(timer.Tick(100f));
        }
    }
}
