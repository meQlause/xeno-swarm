using ALS.Core;
using NUnit.Framework;

namespace ALS.Tests.EditMode
{
    public class CooldownTests
    {
        [Test]
        public void StartsReady()
        {
            var cooldown = new Cooldown();
            Assert.IsTrue(cooldown.IsReady);
            Assert.AreEqual(0f, cooldown.Charge.Sweep);
        }

        [Test]
        public void CountsDownToReady()
        {
            var cooldown = new Cooldown();
            cooldown.Start(4f);
            cooldown.Tick(1f);
            Assert.IsFalse(cooldown.IsReady);
            Assert.AreEqual(0.75f, cooldown.Charge.Sweep, 0.0001f);
            cooldown.Tick(3f);
            Assert.IsTrue(cooldown.IsReady);
            Assert.AreEqual(0f, cooldown.Charge.Sweep);
        }

        [Test]
        public void ReduceCutsRemainingTimeAndNeverGoesNegative()
        {
            var cooldown = new Cooldown();
            cooldown.Start(4f);
            cooldown.Reduce(1f);
            Assert.AreEqual(0.75f, cooldown.Charge.Sweep, 0.0001f);
            cooldown.Reduce(10f);
            Assert.IsTrue(cooldown.IsReady);
        }
    }
}
