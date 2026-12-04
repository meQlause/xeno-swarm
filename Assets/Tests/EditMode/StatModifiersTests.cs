using ALS.Core;
using NUnit.Framework;

namespace ALS.Tests.EditMode
{
    public class StatModifiersTests
    {
        private StatModifiers _stats;

        [SetUp]
        public void SetUp()
        {
            _stats = new StatModifiers();
        }

        [Test]
        public void StartsNeutral()
        {
            Assert.AreEqual(0f, _stats.DamageBonus);
            Assert.AreEqual(0, _stats.Pierce);
            Assert.AreEqual(0, _stats.ExtraBolts);
            Assert.IsFalse(_stats.HasExplosion);
        }

        [Test]
        public void StanceBuffsMultiplyDamageAndAddRateHeatAndExplosion()
        {
            _stats.Apply(UpgradeEffect.Damage, 0.3f);
            _stats.Stance.DamageMultiplier = 2f;
            _stats.Stance.FireRateBonus = 0.25f;
            _stats.Stance.HeatReduction = 0.3f;
            _stats.Stance.IsExplosive = true;
            Assert.AreEqual(1.6f, _stats.DamageBonus, 0.0001f);
            Assert.AreEqual(0.25f, _stats.FireRateBonus, 0.0001f);
            Assert.AreEqual(0.3f, _stats.HeatReduction, 0.0001f);
            Assert.IsTrue(_stats.HasExplosion);
        }

        [Test]
        public void ResetDoesNotClearTheStance()
        {
            _stats.Stance.DamageMultiplier = 2f;
            _stats.Reset();
            Assert.AreEqual(1f, _stats.DamageBonus, 0.0001f);
        }

        [Test]
        public void StacksAddUp()
        {
            _stats.Apply(UpgradeEffect.Damage, 0.15f);
            _stats.Apply(UpgradeEffect.Damage, 0.15f);
            Assert.AreEqual(0.3f, _stats.DamageBonus, 0.0001f);
        }

        [Test]
        public void EachEffectFeedsItsOwnStat()
        {
            _stats.Apply(UpgradeEffect.FireRate, 0.12f);
            _stats.Apply(UpgradeEffect.MoveSpeed, 0.08f);
            _stats.Apply(UpgradeEffect.PickupRadius, 0.4f);
            _stats.Apply(UpgradeEffect.CritChance, 0.05f);
            _stats.Apply(UpgradeEffect.Regen, 1f);
            Assert.AreEqual(0.12f, _stats.FireRateBonus, 0.0001f);
            Assert.AreEqual(0.08f, _stats.MoveSpeedBonus, 0.0001f);
            Assert.AreEqual(0.4f, _stats.PickupRadiusBonus, 0.0001f);
            Assert.AreEqual(0.05f, _stats.CritChanceBonus, 0.0001f);
            Assert.AreEqual(1f, _stats.RegenPerSecond, 0.0001f);
            Assert.AreEqual(0f, _stats.DamageBonus);
        }

        [Test]
        public void CountEffectsAreWholeNumbers()
        {
            _stats.Apply(UpgradeEffect.Pierce, 1f);
            _stats.Apply(UpgradeEffect.Pierce, 1f);
            _stats.Apply(UpgradeEffect.ExtraBolt, 1f);
            Assert.AreEqual(2, _stats.Pierce);
            Assert.AreEqual(1, _stats.ExtraBolts);
        }

        [Test]
        public void ExplosiveSwitchesBlastOn()
        {
            _stats.Apply(UpgradeEffect.Explosive, 1f);
            Assert.IsTrue(_stats.HasExplosion);
        }

        [Test]
        public void ResetClearsEverything()
        {
            _stats.Apply(UpgradeEffect.Armor, 0.15f);
            _stats.Apply(UpgradeEffect.Siege, 1f);
            _stats.Reset();
            Assert.AreEqual(0f, _stats.Armor);
            Assert.IsFalse(_stats.IsActive(UpgradeEffect.Siege));
        }

        [Test]
        public void StoryStatsAccumulate()
        {
            _stats.Apply(UpgradeEffect.RollCooldown, 0.9f);
            _stats.Apply(UpgradeEffect.ScrapGain, 0.25f);
            _stats.Apply(UpgradeEffect.HeatReduction, 0.1f);
            _stats.Apply(UpgradeEffect.HeatReduction, 0.1f);
            Assert.AreEqual(0.9f, _stats.RollCooldownReduction, 0.0001f);
            Assert.AreEqual(0.25f, _stats.ScrapGainBonus, 0.0001f);
            Assert.AreEqual(0.2f, _stats.HeatReduction, 0.0001f);
            Assert.IsTrue(_stats.IsActive(UpgradeEffect.ScrapGain));
        }
    }
}
