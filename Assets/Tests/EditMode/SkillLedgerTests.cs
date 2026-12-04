using ALS.Core;
using ALS.Progression;
using NUnit.Framework;

namespace ALS.Tests.EditMode
{
    public class SkillLedgerTests
    {
        private StoryInventory _inventory;
        private Wallet _wallet;
        private SkillLedger _ledger;

        [SetUp]
        public void SetUp()
        {
            var defs = new[]
            {
                new SkillDef("core", SkillBranch.Core, 0),
                new SkillDef("p1", SkillBranch.Phantom, 5),
                new SkillDef("p2", SkillBranch.Phantom, 8),
                new SkillDef("i1", SkillBranch.Instinct, 6),
                new SkillDef("blitz", SkillBranch.Hybrid, 10),
            };
            var links = new[]
            {
                new SkillLink("core", "p1"),
                new SkillLink("p1", "p2"),
                new SkillLink("core", "i1"),
                new SkillLink("p2", "blitz"),
                new SkillLink("i1", "blitz"),
            };
            _inventory = new StoryInventory();
            _wallet = new Wallet(_inventory);
            _ledger = new SkillLedger(new SkillGraph("core", defs, links), _inventory, _wallet);
        }

        [Test]
        public void RootIsOwnedAndNeighboursAreAvailable()
        {
            Assert.AreEqual(SkillState.Owned, _ledger.StateOf("core"));
            Assert.AreEqual(SkillState.Available, _ledger.StateOf("p1"));
            Assert.AreEqual(SkillState.Locked, _ledger.StateOf("p2"));
        }

        [Test]
        public void UnlockSpendsEmberAndOpensTheNextNode()
        {
            _wallet.Add(Currency.Ember, 6);
            Assert.IsTrue(_ledger.TryUnlock("p1"));
            Assert.AreEqual(1, _wallet.Balance(Currency.Ember));
            Assert.AreEqual(SkillState.Owned, _ledger.StateOf("p1"));
            Assert.AreEqual(SkillState.Available, _ledger.StateOf("p2"));
        }

        [Test]
        public void CannotUnlockWithoutEmberOrConnectionOrTwice()
        {
            Assert.IsFalse(_ledger.TryUnlock("p1"));
            _wallet.Add(Currency.Ember, 100);
            Assert.IsFalse(_ledger.TryUnlock("p2"));
            Assert.IsTrue(_ledger.TryUnlock("p1"));
            Assert.IsFalse(_ledger.TryUnlock("p1"));
            Assert.IsFalse(_ledger.TryUnlock("missing"));
            Assert.AreEqual(95, _wallet.Balance(Currency.Ember));
        }

        [Test]
        public void HybridNeedsANodeFromEveryNeighbouringBranch()
        {
            _wallet.Add(Currency.Ember, 100);
            _ledger.TryUnlock("p1");
            _ledger.TryUnlock("p2");
            Assert.AreEqual(SkillState.Locked, _ledger.StateOf("blitz"));
            _ledger.TryUnlock("i1");
            Assert.AreEqual(SkillState.Available, _ledger.StateOf("blitz"));
            Assert.IsTrue(_ledger.TryUnlock("blitz"));
        }

        [Test]
        public void RespecRefundsEverythingAndKeepsOnlyTheRoot()
        {
            _wallet.Add(Currency.Ember, 19);
            _ledger.TryUnlock("p1");
            _ledger.TryUnlock("p2");
            _ledger.TryUnlock("i1");
            Assert.AreEqual(0, _wallet.Balance(Currency.Ember));
            Assert.AreEqual(19, _ledger.Respec());
            Assert.AreEqual(19, _wallet.Balance(Currency.Ember));
            Assert.AreEqual(SkillState.Locked, _ledger.StateOf("p2"));
            Assert.IsTrue(_ledger.IsOwned("core"));
        }

        [Test]
        public void RespecIgnoresUnknownSavedIdsAndRaisesChanged()
        {
            _inventory.Skills.Add("removed_node");
            var changes = 0;
            _ledger.Changed += () => changes++;
            Assert.AreEqual(0, _ledger.Respec());
            Assert.AreEqual(0, _inventory.Skills.Count);
            Assert.AreEqual(1, changes);
        }
    }
}
