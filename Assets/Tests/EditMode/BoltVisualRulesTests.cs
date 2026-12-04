using ALS.Weapons;
using NUnit.Framework;

namespace ALS.Tests.EditMode
{
    public class BoltVisualRulesTests
    {
        [Test]
        public void StartsAtFullDrop()
        {
            Assert.AreEqual(1f, BoltVisualRules.Drop(1f, 0f, 2f), 0.0001f);
        }

        [Test]
        public void HalfwayIsHalfDrop()
        {
            Assert.AreEqual(0.5f, BoltVisualRules.Drop(1f, 1f, 2f), 0.0001f);
        }

        [Test]
        public void ReachesZeroAtEaseDistanceAndStays()
        {
            Assert.AreEqual(0f, BoltVisualRules.Drop(1f, 2f, 2f), 0.0001f);
            Assert.AreEqual(0f, BoltVisualRules.Drop(1f, 9f, 2f), 0.0001f);
        }

        [Test]
        public void NegativeDropRisesTowardsZero()
        {
            Assert.AreEqual(-0.5f, BoltVisualRules.Drop(-1f, 1f, 2f), 0.0001f);
        }
    }
}
