using ALS.Combat;
using ALS.Core;
using ALS.Feedback;
using ALS.Map;
using NUnit.Framework;
using UnityEngine;

namespace ALS.Tests.EditMode
{
    public class LivingLootTests
    {
        private static readonly ItemOption[] _items =
        {
            new ItemOption(ItemKind.Overdrive, 1, 1f),
            new ItemOption(ItemKind.Grenade, 2, 3f),
        };

        [Test]
        public void BuffRunsOutAfterItsSeconds()
        {
            var ledger = new BuffLedger();
            ledger.Activate(BuffKind.Overdrive, 15f);
            ledger.Tick(14f);
            Assert.IsTrue(ledger.IsActive(BuffKind.Overdrive));
            ledger.Tick(1.5f);
            Assert.IsFalse(ledger.IsActive(BuffKind.Overdrive));
        }

        [Test]
        public void ReCollectingRefreshesWithoutStacking()
        {
            var ledger = new BuffLedger();
            ledger.Activate(BuffKind.Shield, 20f);
            ledger.Tick(10f);
            ledger.Activate(BuffKind.Shield, 20f);
            Assert.AreEqual(20f, ledger.Remaining(BuffKind.Shield), 0.001f);
        }

        [Test]
        public void ExpiryAndStartRaiseChanged()
        {
            var ledger = new BuffLedger();
            var events = 0;
            ledger.Changed += (_, _) => events++;
            ledger.Activate(BuffKind.Piercing, 1f);
            ledger.Tick(2f);
            Assert.AreEqual(2, events);
        }

        [TestCase(ItemKind.Overdrive, true)]
        [TestCase(ItemKind.Grenade, false)]
        [TestCase(ItemKind.Lore, false)]
        public void OnlyBuffItemsMapToBuffs(ItemKind item, bool expected)
        {
            Assert.AreEqual(expected, BuffLedger.TryFrom(item, out _));
        }

        [Test]
        public void ShieldAbsorbsDamageBeforeHealth()
        {
            var health = new Health(100);
            health.SetShield(25);
            health.Damage(new DamageInfo(40, false, Vector3.zero, Vector3.forward));
            Assert.AreEqual(0, health.Shield);
            Assert.AreEqual(85, health.Current);
        }

        [Test]
        public void ShieldBelowDamageLeavesHealthUntouched()
        {
            var health = new Health(100);
            health.SetShield(25);
            health.Damage(new DamageInfo(10, false, Vector3.zero, Vector3.forward));
            Assert.AreEqual(15, health.Shield);
            Assert.AreEqual(100, health.Current);
        }

        [Test]
        public void ItemRollNeedsTheChance()
        {
            Assert.IsTrue(LootRoller.RollItem(new SequenceRandom(0.5f, 0.1f, 0f), _items, 0.5f).IsNone);
            Assert.AreEqual(
                ItemKind.Grenade,
                LootRoller.RollItem(new SequenceRandom(0.1f, 0.9f, 0f), _items, 0.5f).Kind
            );
        }

        [Test]
        public void ItemRollWithoutOptionsDropsNothing()
        {
            Assert.IsTrue(LootRoller.RollItem(new SequenceRandom(0f), null, 1f).IsNone);
        }

        [TestCase(0.005f, 3)]
        [TestCase(0.5f, 0)]
        public void EmberIsRare(float roll, int expected)
        {
            Assert.AreEqual(expected, LootRoller.RollEmber(new SequenceRandom(roll), 0.01f, 3));
        }

        [Test]
        public void LootCarriesExtras()
        {
            var loot = new LootDrop(5, false, false).WithExtras(new ItemDrop(ItemKind.Shield, 1, null), 3, 4);
            Assert.AreEqual(5, loot.Scrap);
            Assert.AreEqual(ItemKind.Shield, loot.Item.Kind);
            Assert.AreEqual(3, loot.Ember);
            Assert.AreEqual(4, loot.TrapCrawlers);
        }

        [Test]
        public void LoreIsStoredOnce()
        {
            var inventory = new StoryInventory();
            Assert.IsTrue(inventory.AddLore("log_01"));
            Assert.IsFalse(inventory.AddLore("log_01"));
            Assert.AreEqual(1, inventory.Lore.Count);
        }

        [Test]
        public void BuffBonusesReachTheStats()
        {
            var stats = new StatModifiers { BuffFireRate = 0.3f, BuffPierce = 2 };
            Assert.AreEqual(0.3f, stats.FireRateBonus, 0.001f);
            Assert.AreEqual(2, stats.Pierce);
        }

        [Test]
        public void PopArcStartsAndEndsOnTheGround()
        {
            Assert.AreEqual(0f, PopArc.Height(0f, 0.9f), 0.001f);
            Assert.AreEqual(0.9f, PopArc.Height(0.5f, 0.9f), 0.001f);
            Assert.AreEqual(0f, PopArc.Height(1f, 0.9f), 0.001f);
            Assert.AreEqual(1f, PopArc.Reach(1f), 0.001f);
        }

        [Test]
        public void GrenadeDetonatesAfterTheFuse()
        {
            var queue = new GrenadeQueue(2, 0.6f);
            Assert.IsTrue(queue.TryThrow(Vector3.forward));
            Assert.IsFalse(queue.TryDetonate(0.5f, out _));
            Assert.IsTrue(queue.TryDetonate(0.2f, out var target));
            Assert.AreEqual(Vector3.forward, target);
        }

        [Test]
        public void GrenadeQueueRefusesWhenFull()
        {
            var queue = new GrenadeQueue(1, 0.6f);
            queue.TryThrow(Vector3.zero);
            Assert.IsFalse(queue.TryThrow(Vector3.one));
        }

        private sealed class SequenceRandom : IRandomSource
        {
            private readonly float[] _values;
            private int _index;

            public SequenceRandom(params float[] values)
            {
                _values = values;
            }

            public float NextValue()
            {
                return _values[_index++];
            }
        }
    }
}
