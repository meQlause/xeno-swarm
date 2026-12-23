using System.Collections.Generic;
using ALS.Combat;
using NUnit.Framework;
using UnityEngine;

namespace ALS.Tests.EditMode
{
    public class HealthTests
    {
        private Health _health;
        private List<(int, int)> _changes;
        private List<DamageInfo> _hits;
        private int _deaths;

        [SetUp]
        public void SetUp()
        {
            _health = new Health(100);
            _changes = new List<(int, int)>();
            _hits = new List<DamageInfo>();
            _deaths = 0;
            _health.Changed += (current, max) => _changes.Add((current, max));
            _health.Damaged += _hits.Add;
            _health.Died += () => _deaths++;
        }

        [Test]
        public void MirrorFollowsTheAuthoritativeValueAndClamps()
        {
            _health.Mirror(40);
            Assert.AreEqual(40, _health.Current);
            Assert.AreEqual((40, 100), _changes[^1]);
            _health.Mirror(500);
            Assert.AreEqual(100, _health.Current);
            _health.Mirror(-5);
            Assert.AreEqual(0, _health.Current);
        }

        [Test]
        public void StartsFull()
        {
            Assert.AreEqual(100, _health.Current);
            Assert.AreEqual(100, _health.Max);
            Assert.IsFalse(_health.IsDead);
        }

        [Test]
        public void DamageReducesCurrentAndRaisesEvents()
        {
            _health.Damage(Hit(30));
            Assert.AreEqual(70, _health.Current);
            Assert.AreEqual(30, _hits[0].Amount);
            Assert.AreEqual((70, 100), _changes[0]);
        }

        [Test]
        public void ResetRevivesWithNewMax()
        {
            _health.Damage(Hit(500));
            _health.Reset(40);
            Assert.IsFalse(_health.IsDead);
            Assert.AreEqual((40, 40), (_health.Current, _health.Max));
            _health.Damage(Hit(500));
            Assert.AreEqual(2, _deaths);
        }

        [Test]
        public void OverkillClampsAtZeroAndDiesOnce()
        {
            _health.Damage(Hit(500));
            _health.Damage(Hit(10));
            Assert.AreEqual(0, _health.Current);
            Assert.IsTrue(_health.IsDead);
            Assert.AreEqual(1, _deaths);
            Assert.AreEqual(1, _hits.Count);
            Assert.AreEqual(1, _changes.Count);
        }

        [Test]
        public void HealClampsAtMax()
        {
            _health.Damage(Hit(10));
            _health.Heal(50);
            Assert.AreEqual(100, _health.Current);
            Assert.AreEqual((100, 100), _changes[1]);
        }

        [Test]
        public void NoHealWhenDead()
        {
            _health.Damage(Hit(100));
            _health.Heal(50);
            Assert.AreEqual(0, _health.Current);
            Assert.AreEqual(1, _changes.Count);
        }

        [Test]
        public void SetMaxWithFillRaisesCurrentByDifference()
        {
            _health.Damage(Hit(40));
            _health.SetMax(120, true);
            Assert.AreEqual(80, _health.Current);
            Assert.AreEqual(120, _health.Max);
            Assert.AreEqual((80, 120), _changes[1]);
        }

        [Test]
        public void SetMaxWithoutFillKeepsCurrent()
        {
            _health.Damage(Hit(40));
            _health.SetMax(120, false);
            Assert.AreEqual(60, _health.Current);
        }

        [Test]
        public void SetMaxLowerClampsCurrent()
        {
            _health.SetMax(50, false);
            Assert.AreEqual(50, _health.Current);
        }

        [Test]
        public void SetMaxDoesNotReviveDead()
        {
            _health.Damage(Hit(100));
            _health.SetMax(200, true);
            Assert.IsTrue(_health.IsDead);
        }

        [Test]
        public void ArmorReducesDamageButKeepsAtLeastOne()
        {
            _health.SetArmor(0.15f);
            _health.Damage(new DamageInfo(20, false, Vector3.zero, Vector3.forward));
            Assert.AreEqual(83, _health.Current);
            _health.SetArmor(0.9f);
            _health.Damage(new DamageInfo(1, false, Vector3.zero, Vector3.forward));
            Assert.AreEqual(82, _health.Current);
        }

        [Test]
        public void ArmorIsCappedAtNinetyPercent()
        {
            _health.SetArmor(5f);
            Assert.AreEqual(0.9f, _health.Armor, 0.0001f);
        }

        [Test]
        public void GuardRewritesTheHitBeforeItLandsAndIsReported()
        {
            var reported = 0;
            _health.Damaged += info => reported = info.Amount;
            _health.SetGuard(new HalvingGuard());
            _health.Damage(Hit(20));
            Assert.AreEqual(90, _health.Current);
            Assert.AreEqual(10, reported);
        }

        private static DamageInfo Hit(int amount)
        {
            return new DamageInfo(amount, false, Vector3.zero, Vector3.up);
        }

        private sealed class HalvingGuard : IDamageGuard
        {
            public DamageInfo Filter(DamageInfo info) => info.WithAmount(info.Amount / 2);
        }
    }
}
