using ALS.Combat;
using ALS.Core;
using NUnit.Framework;
using UnityEngine;

namespace ALS.Tests.EditMode
{
    public class LastBreathTests
    {
        private StatModifiers _stats;
        private LastBreath _rule;

        [SetUp]
        public void CreateRule()
        {
            _stats = new StatModifiers();
            _rule = new LastBreath(_stats, 0.5f);
        }

        [Test]
        public void DoesNothingWithoutTheSkill()
        {
            Assert.IsFalse(_rule.TryRescue(100, out _));
        }

        [Test]
        public void RescuesOncePerCheckpointWithAFractionOfMaxHealth()
        {
            _stats.Apply(UpgradeEffect.LastBreath, 1f);
            Assert.IsTrue(_rule.TryRescue(100, out var health));
            Assert.AreEqual(50, health);
            Assert.IsFalse(_rule.TryRescue(100, out _));
            _rule.Rearm();
            Assert.IsTrue(_rule.TryRescue(100, out _));
        }

        [Test]
        public void NeverRescuesWithLessThanOneHealth()
        {
            _stats.Apply(UpgradeEffect.LastBreath, 1f);
            _rule.TryRescue(1, out var health);
            Assert.AreEqual(1, health);
        }

        [Test]
        public void HealthUsesTheRescueInsteadOfDying()
        {
            _stats.Apply(UpgradeEffect.LastBreath, 1f);
            var health = new Health(100);
            health.SetDeathSave(_rule);
            var rescued = 0;
            var died = 0;
            health.Rescued += () => rescued++;
            health.Died += () => died++;
            health.Damage(new DamageInfo(500, false, Vector3.zero, Vector3.forward));
            Assert.AreEqual(50, health.Current);
            Assert.AreEqual(1, rescued);
            Assert.AreEqual(0, died);
            health.Damage(new DamageInfo(500, false, Vector3.zero, Vector3.forward));
            Assert.IsTrue(health.IsDead);
            Assert.AreEqual(1, died);
        }
    }
}
