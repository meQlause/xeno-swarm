using ALS.Core;
using NUnit.Framework;

namespace ALS.Tests.EditMode
{
    public class StillnessTimerTests
    {
        [Test]
        public void IsStillAfterTheThreshold()
        {
            var timer = new StillnessTimer(1f);
            timer.Tick(0.6f, false);
            Assert.IsFalse(timer.IsStill);
            timer.Tick(0.5f, false);
            Assert.IsTrue(timer.IsStill);
        }

        [Test]
        public void MovingResetsTheTimer()
        {
            var timer = new StillnessTimer(1f);
            timer.Tick(2f, false);
            timer.Tick(0.1f, true);
            Assert.IsFalse(timer.IsStill);
            timer.Tick(0.9f, false);
            Assert.IsFalse(timer.IsStill);
        }
    }
}
