using ALS.Core;
using ALS.Game;
using NUnit.Framework;

namespace ALS.Tests.EditMode
{
    public class ActiveSlotTests
    {
        [Test]
        public void NothingOwnedResolvesToNone()
        {
            Assert.AreEqual(ActiveKind.None, ActiveSlot.Resolve(ActiveKind.Echo, false, false));
            Assert.AreEqual(ActiveKind.None, ActiveSlot.Resolve(ActiveKind.None, false, false));
        }

        [Test]
        public void TheOnlyOwnedSkillIsEquippedWhateverWasChosen()
        {
            Assert.AreEqual(ActiveKind.Echo, ActiveSlot.Resolve(ActiveKind.None, false, true));
            Assert.AreEqual(ActiveKind.Echo, ActiveSlot.Resolve(ActiveKind.Shockwave, false, true));
            Assert.AreEqual(ActiveKind.Shockwave, ActiveSlot.Resolve(ActiveKind.Echo, true, false));
        }

        [Test]
        public void WithBothOwnedTheChoiceWins()
        {
            Assert.AreEqual(ActiveKind.Echo, ActiveSlot.Resolve(ActiveKind.Echo, true, true));
            Assert.AreEqual(ActiveKind.Shockwave, ActiveSlot.Resolve(ActiveKind.Shockwave, true, true));
        }

        [Test]
        public void WithBothOwnedAndNoChoiceShockwaveIsDefault()
        {
            Assert.AreEqual(ActiveKind.Shockwave, ActiveSlot.Resolve(ActiveKind.None, true, true));
        }

        [Test]
        public void CooldownBlocksUseAndNoneCanNeverBeUsed()
        {
            var slot = new ActiveSlot();
            Assert.IsTrue(slot.CanUse(ActiveKind.Echo));
            Assert.IsFalse(slot.CanUse(ActiveKind.None));
            slot.Cooldown.Start(5f);
            Assert.IsFalse(slot.CanUse(ActiveKind.Echo));
            slot.Cooldown.Tick(5f);
            Assert.IsTrue(slot.CanUse(ActiveKind.Echo));
        }
    }
}
