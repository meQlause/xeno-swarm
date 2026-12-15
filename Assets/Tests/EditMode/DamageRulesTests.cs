using ALS.Combat;
using ALS.Core;
using NUnit.Framework;
using UnityEngine;

namespace ALS.Tests.EditMode
{
    public class DamageRulesTests
    {
        [Test]
        public void RollBelowChanceIsCrit()
        {
            var info = Roll(0.1f, new HitStats(10, 0f, 0.2f, 2f));
            Assert.IsTrue(info.IsCrit);
            Assert.AreEqual(20, info.Amount);
        }

        [Test]
        public void RollEqualToChanceIsNotCrit()
        {
            var info = Roll(0.2f, new HitStats(10, 0f, 0.2f, 2f));
            Assert.IsFalse(info.IsCrit);
            Assert.AreEqual(10, info.Amount);
        }

        [Test]
        public void BonusScalesDamage()
        {
            Assert.AreEqual(15, Roll(0.9f, new HitStats(10, 0.5f, 0f, 2f)).Amount);
        }

        [Test]
        public void BonusAndCritCombine()
        {
            Assert.AreEqual(30, Roll(0f, new HitStats(10, 0.5f, 1f, 2f)).Amount);
        }

        [Test]
        public void HalfRoundsToEven()
        {
            var stats = new HitStats(5, -0.5f, 0f, 1f);
            Assert.AreEqual(2, Roll(0.9f, stats).Amount);
        }

        [Test]
        public void RoundsToNearest()
        {
            Assert.AreEqual(11, Roll(0.9f, new HitStats(10, 0.14f, 0f, 1f)).Amount);
            Assert.AreEqual(11, Roll(0.9f, new HitStats(10, 0.1f, 0f, 1f)).Amount);
        }

        [Test]
        public void KeepsPointAndDirection()
        {
            var info = Roll(0.9f, new HitStats(10, 0f, 0f, 2f));
            Assert.AreEqual(Vector3.one, info.Point);
            Assert.AreEqual(Vector3.forward, info.Direction);
        }

        [Test]
        public void RollIsStampedAsPlayerTeam()
        {
            Assert.AreEqual(DamageTeam.Players, Roll(0.9f, new HitStats(10, 0f, 0f, 2f)).Team);
        }

        [Test]
        public void ModifiersKeepTeam()
        {
            var info = Roll(0.9f, new HitStats(10, 0f, 0f, 2f));
            Assert.AreEqual(DamageTeam.Players, info.WithKind(DamageKind.Fire).Team);
            Assert.AreEqual(DamageTeam.Players, info.WithAmount(3).Team);
        }

        [Test]
        public void PlainDamageIsNeutral()
        {
            Assert.AreEqual(DamageTeam.Neutral, new DamageInfo(5, false, Vector3.zero, Vector3.forward).Team);
        }

        private static DamageInfo Roll(float roll, HitStats stats)
        {
            return new DamageRules(new FixedRandom(roll)).Roll(stats, Vector3.one, Vector3.forward);
        }

        private sealed class FixedRandom : IRandomSource
        {
            private readonly float _value;

            public FixedRandom(float value)
            {
                _value = value;
            }

            public float NextValue()
            {
                return _value;
            }
        }
    }
}
