using ALS.Game;
using NUnit.Framework;

namespace ALS.Tests.EditMode
{
    public class ActiveSlotTests
    {
        private ActiveSlot _slot;

        [SetUp]
        public void CreateSlot()
        {
            _slot = new ActiveSlot();
        }

        [Test]
        public void NothingOwnedNothingToUse()
        {
            Assert.IsFalse(_slot.TryUse(false, false, out var kind));
            Assert.AreEqual(ActiveKind.None, kind);
        }

        [Test]
        public void UsesTheOnlyOwnedSkill()
        {
            Assert.IsTrue(_slot.TryUse(false, true, out var kind));
            Assert.AreEqual(ActiveKind.Echo, kind);
            Assert.IsTrue(_slot.TryUse(true, false, out kind));
            Assert.AreEqual(ActiveKind.Shockwave, kind);
        }

        [Test]
        public void CooldownBlocksUse()
        {
            _slot.Cooldown.Start(5f);
            Assert.IsFalse(_slot.TryUse(true, false, out _));
            _slot.Cooldown.Tick(5f);
            Assert.IsTrue(_slot.TryUse(true, false, out _));
        }

        [Test]
        public void BothOwnedAlternateStartingWithShockwave()
        {
            _slot.TryUse(true, true, out var first);
            _slot.TryUse(true, true, out var second);
            _slot.TryUse(true, true, out var third);
            Assert.AreEqual(ActiveKind.Shockwave, first);
            Assert.AreEqual(ActiveKind.Echo, second);
            Assert.AreEqual(ActiveKind.Shockwave, third);
        }

        [Test]
        public void ABlockedUseDoesNotAdvanceTheAlternation()
        {
            _slot.TryUse(true, true, out _);
            _slot.Cooldown.Start(5f);
            _slot.TryUse(true, true, out _);
            _slot.Cooldown.Tick(5f);
            _slot.TryUse(true, true, out var next);
            Assert.AreEqual(ActiveKind.Echo, next);
        }
    }
}
