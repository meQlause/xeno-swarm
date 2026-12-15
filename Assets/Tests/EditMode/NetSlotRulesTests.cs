using ALS.Net;
using NUnit.Framework;

namespace ALS.Tests.EditMode
{
    public class NetSlotRulesTests
    {
        [Test]
        public void TwoSlotsGiveDistinctSlotsToClientsOneAndTwo()
        {
            Assert.AreNotEqual(NetSlotRules.SlotFor(1, 2), NetSlotRules.SlotFor(2, 2));
        }

        [Test]
        public void SlotWrapsAroundTheSlotCount()
        {
            Assert.AreEqual(NetSlotRules.SlotFor(1, 2), NetSlotRules.SlotFor(3, 2));
        }

        [Test]
        public void NoSlotsReturnsZero()
        {
            Assert.AreEqual(0, NetSlotRules.SlotFor(5, 0));
        }
    }
}
