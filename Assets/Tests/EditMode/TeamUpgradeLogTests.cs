using System.Reflection;
using ALS.Combat;
using ALS.Core;
using ALS.Game;
using ALS.Progression;
using NUnit.Framework;
using UnityEngine;

namespace ALS.Tests.EditMode
{
    public class TeamUpgradeLogTests
    {
        private const int HealthBonus = 20;
        private const int BaseHealth = 100;

        [Test]
        public void EnrollReplaysEarlierHealthUpgrades()
        {
            var log = new TeamUpgradeLog(new[] { Make(UpgradeEffect.MaxHealth), Make(UpgradeEffect.Regen) });
            log.Record(0);
            log.Record(1);
            log.Record(0);
            var health = new Health(BaseHealth);
            log.Enroll(health);
            Assert.AreEqual(BaseHealth + (HealthBonus * 2), health.Max);
            Assert.AreEqual(BaseHealth + (HealthBonus * 2), health.Current);
        }

        [Test]
        public void EnrolledHealthIsListedUntilWithdrawn()
        {
            var log = new TeamUpgradeLog(new[] { Make(UpgradeEffect.MaxHealth) });
            var health = new Health(BaseHealth);
            log.Enroll(health);
            Assert.AreEqual(1, log.Healths.Count);
            log.Withdraw(health);
            Assert.AreEqual(0, log.Healths.Count);
        }

        [Test]
        public void ReplayDoesNotEnroll()
        {
            var log = new TeamUpgradeLog(new[] { Make(UpgradeEffect.MaxHealth) });
            log.Record(0);
            var health = new Health(BaseHealth);
            log.Replay(health);
            Assert.AreEqual(BaseHealth + HealthBonus, health.Max);
            Assert.AreEqual(0, log.Healths.Count);
        }

        [Test]
        public void RecordKeepsTheOrderTaken()
        {
            var log = new TeamUpgradeLog(new[] { Make(UpgradeEffect.MaxHealth) });
            log.Record(0);
            log.Record(0);
            CollectionAssert.AreEqual(new[] { 0, 0 }, log.Taken);
        }

        private static UpgradeData Make(UpgradeEffect effect)
        {
            var data = ScriptableObject.CreateInstance<UpgradeData>();
            SetField(data, "_effect", effect);
            SetField(data, "_amount", (float)HealthBonus);
            return data;
        }

        private static void SetField(object target, string fieldName, object value)
        {
            target
                .GetType()
                .GetField(fieldName, BindingFlags.NonPublic | BindingFlags.Instance)
                .SetValue(target, value);
        }
    }
}
