using ALS.Player;
using NUnit.Framework;

namespace ALS.Tests.EditMode
{
    public class JumpRulesTests
    {
        [Test]
        public void HeightStartsAtZeroPeaksAtTheRiseFractionAndLandsAtZero()
        {
            Assert.AreEqual(0f, JumpRules.Height(0f, 2.7f, 0.35f), 0.0001f);
            Assert.AreEqual(2.7f, JumpRules.Height(0.35f, 2.7f, 0.35f), 0.0001f);
            Assert.AreEqual(0f, JumpRules.Height(1f, 2.7f, 0.35f), 0.0001f);
        }

        [Test]
        public void BurstRisesFasterThanItFalls()
        {
            Assert.Greater(JumpRules.Height(0.175f, 2.7f, 0.35f), 0.7f * 2.7f);
            Assert.Greater(JumpRules.Height(0.5f, 2.7f, 0.35f), 0.8f * 2.7f);
        }

        [Test]
        public void HeightIsClampedOutsideTheJump()
        {
            Assert.AreEqual(0f, JumpRules.Height(-1f, 2.7f, 0.35f), 0.0001f);
            Assert.AreEqual(0f, JumpRules.Height(2f, 2.7f, 0.35f), 0.0001f);
        }

        [Test]
        public void OutOfReachOnlyAboveTheReachHeight()
        {
            Assert.IsFalse(JumpRules.IsOutOfReach(0.5f, 0.5f));
            Assert.IsTrue(JumpRules.IsOutOfReach(0.51f, 0.5f));
        }

        [Test]
        public void RefillIsTheInverseOfTheCooldownFill()
        {
            Assert.AreEqual(1f, JumpRules.Refill(0f), 0.0001f);
            Assert.AreEqual(0.25f, JumpRules.Refill(0.75f), 0.0001f);
            Assert.AreEqual(0f, JumpRules.Refill(1f), 0.0001f);
        }
    }
}
