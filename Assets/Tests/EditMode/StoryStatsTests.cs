using ALS.Combat;
using ALS.Core;
using ALS.Game;
using ALS.Progression;
using NUnit.Framework;

namespace ALS.Tests.EditMode
{
    public class StoryStatsTests
    {
        private const int BaseHealth = 100;
        private StoryInventory _inventory;
        private StoryLedgers _ledgers;
        private StatModifiers _stats;
        private Health _health;

        [SetUp]
        public void SetUp()
        {
            var defs = StoryDataAssets.LoadDefinitions();
            _inventory = new StoryInventory { Ember = 1000, Scrap = 1000 };
            _ledgers = new StoryLedgers(defs, _inventory);
            _stats = new StatModifiers();
            _health = new Health(BaseHealth);
            var story = new StoryStats(defs, _ledgers, _stats, _health);
            _ledgers.Skills.Changed += story.Apply;
            _ledgers.Upgrades.Changed += story.Apply;
        }

        [Test]
        public void TradeOffNodesApplyBothSides()
        {
            _ledgers.Skills.TryUnlock("heavy_frame");
            Assert.AreEqual(0.3f, _stats.DamageBonus, 0.0001f);
            Assert.AreEqual(-0.1f, _stats.MoveSpeedBonus, 0.0001f);
        }

        [Test]
        public void IronSkinRaisesMaxHealthAndArmour()
        {
            _ledgers.Skills.TryUnlock("heavy_frame");
            _ledgers.Skills.TryUnlock("stagger_shot");
            _ledgers.Skills.TryUnlock("iron_skin");
            Assert.AreEqual(BaseHealth + 40, _health.Max);
            Assert.AreEqual(0.15f, _health.Armor, 0.0001f);
        }

        [Test]
        public void GlassCannonCutsMaxHealthByAFifth()
        {
            foreach (var id in new[] { "quick_step", "ghost_roll", "hunters_eye", "glass_cannon" })
            {
                Assert.IsTrue(_ledgers.Skills.TryUnlock(id), id);
            }

            Assert.AreEqual(80, _health.Max);
            Assert.AreEqual(1f, _stats.CritMultiplierBonus, 0.0001f);
            Assert.AreEqual(0.15f, _stats.CritChanceBonus, 0.0001f);
            Assert.AreEqual(0.9f, _stats.RollCooldownReduction, 0.0001f);
        }

        [Test]
        public void RespecWipesEveryNodeEffectAndRestoresBaseHealth()
        {
            _ledgers.Skills.TryUnlock("heavy_frame");
            _ledgers.Skills.TryUnlock("stagger_shot");
            _ledgers.Skills.TryUnlock("iron_skin");
            _ledgers.Skills.Respec();
            Assert.AreEqual(0f, _stats.DamageBonus);
            Assert.AreEqual(BaseHealth, _health.Max);
            Assert.AreEqual(0f, _health.Armor);
            Assert.AreEqual(1000, _inventory.Ember);
        }

        [Test]
        public void WeaponTiersStackAndSurviveRespec()
        {
            _ledgers.Upgrades.TryBuy("pistol.damage");
            _ledgers.Upgrades.TryBuy("pistol.damage");
            _ledgers.Upgrades.TryBuy("pistol.heat");
            _ledgers.Skills.Respec();
            Assert.AreEqual(0.3f, _stats.DamageBonus, 0.0001f);
            Assert.AreEqual(0.1f, _stats.HeatReduction, 0.0001f);
        }

        [Test]
        public void ScavengerRaisesScrapGainAndPickupRadius()
        {
            foreach (var id in new[] { "sixth_sense", "scavenger" })
            {
                _ledgers.Skills.TryUnlock(id);
            }

            Assert.AreEqual(0.25f, _stats.ScrapGainBonus, 0.0001f);
            Assert.AreEqual(0.5f, _stats.PickupRadiusBonus, 0.0001f);
        }
    }
}
