using ALS.Game;
using NUnit.Framework;

namespace ALS.Tests.EditMode
{
    public class SpawnSlotsTests
    {
        [Test]
        public void PicksTheRequestedSlotWhenOpen()
        {
            Assert.AreEqual(1, SpawnSlots.Pick(1, new[] { false, false, false }));
        }

        [Test]
        public void SkipsSealedSlotsAndWraps()
        {
            Assert.AreEqual(0, SpawnSlots.Pick(1, new[] { false, true, true }));
        }

        [Test]
        public void ReturnsNoSlotWhenEverySlotIsSealed()
        {
            Assert.AreEqual(-1, SpawnSlots.Pick(4, new[] { true, true }));
        }
    }
}
