using ALS.Core;
using ALS.Game;
using NUnit.Framework;
using UnityEngine;

namespace ALS.Tests.EditMode
{
    public class StanceCalculatorTests
    {
        private StatModifiers _stats;
        private StanceCalculator _calculator;

        [SetUp]
        public void CreateCalculator()
        {
            _stats = new StatModifiers();
            _calculator = new StanceCalculator(_stats, ScriptableObject.CreateInstance<SkillTuning>());
        }

        [Test]
        public void NoSkillsMeansNoBuffs()
        {
            _calculator.Apply(State(true, true, true, true));
            Assert.AreEqual(0f, _stats.DamageBonus, 0.0001f);
            Assert.AreEqual(0f, _stats.FireRateBonus);
            Assert.IsFalse(_stats.HasExplosion);
            Assert.AreEqual(1f, _stats.Stance.MoveScale);
        }

        [Test]
        public void BraceNeedsStillnessAndGivesDamageAndNoKnockback()
        {
            _stats.Apply(UpgradeEffect.Brace, 1f);
            _calculator.Apply(State(still: false));
            Assert.AreEqual(0f, _stats.DamageBonus, 0.0001f);
            _calculator.Apply(State(still: true));
            Assert.AreEqual(0.25f, _stats.DamageBonus, 0.0001f);
            Assert.IsTrue(_stats.Stance.IsKnockbackImmune);
        }

        [Test]
        public void SiegeDoublesDamageRootsAndExplodes()
        {
            _stats.Apply(UpgradeEffect.Siege, 1f);
            _stats.Apply(UpgradeEffect.Damage, 0.3f);
            _calculator.Apply(State(planted: true));
            Assert.AreEqual(1.6f, _stats.DamageBonus, 0.0001f);
            Assert.IsTrue(_stats.HasExplosion);
            Assert.AreEqual(0f, _stats.Stance.MoveScale);
            _calculator.Apply(State(planted: false));
            Assert.IsFalse(_stats.HasExplosion);
            Assert.AreEqual(0.3f, _stats.DamageBonus, 0.0001f);
        }

        [Test]
        public void UnstoppableLetsAPlantedPlayerCrawl()
        {
            _stats.Apply(UpgradeEffect.Siege, 1f);
            _stats.Apply(UpgradeEffect.Unstoppable, 1f);
            _calculator.Apply(State(planted: true));
            Assert.Greater(_stats.Stance.MoveScale, 0f);
            Assert.Less(_stats.Stance.MoveScale, 1f);
        }

        [Test]
        public void RunAndGunOnlyWhileMoving()
        {
            _stats.Apply(UpgradeEffect.RunAndGun, 1f);
            _calculator.Apply(State(moving: true));
            Assert.AreEqual(0.25f, _stats.FireRateBonus, 0.0001f);
            Assert.AreEqual(0.3f, _stats.HeatReduction, 0.0001f);
            _calculator.Apply(State(moving: false));
            Assert.AreEqual(0f, _stats.FireRateBonus);
            Assert.AreEqual(0f, _stats.HeatReduction);
        }

        [Test]
        public void BulletDancerDoublesDamageWhileShotsRemain()
        {
            _stats.Apply(UpgradeEffect.BulletDancer, 1f);
            _calculator.Apply(State(shots: true));
            Assert.AreEqual(1f, _stats.DamageBonus, 0.0001f);
            _calculator.Apply(State(shots: false));
            Assert.AreEqual(0f, _stats.DamageBonus, 0.0001f);
        }

        [Test]
        public void StatResetKeepsTheStanceUntilItIsRecomputed()
        {
            _stats.Apply(UpgradeEffect.Siege, 1f);
            _calculator.Apply(State(planted: true));
            _stats.Reset();
            Assert.AreEqual(0f, _stats.Stance.MoveScale);
        }

        private static StanceState State(
            bool moving = false,
            bool still = false,
            bool planted = false,
            bool shots = false
        )
        {
            return new StanceState(moving, still, planted, shots);
        }
    }
}
