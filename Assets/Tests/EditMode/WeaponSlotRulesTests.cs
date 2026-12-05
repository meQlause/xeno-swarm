using ALS.Game;
using NUnit.Framework;

namespace ALS.Tests.EditMode
{
    public class WeaponSlotRulesTests
    {
        [TestCase(true, false)]
        [TestCase(false, true)]
        public void LockedSlotsAreHiddenInEveryMode(bool isLocked, bool expected)
        {
            Assert.AreEqual(expected, WeaponSlotRules.IsShown(isLocked));
        }
    }
}
