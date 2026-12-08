using ALS.Combat;
using ALS.Core;
using NUnit.Framework;
using UnityEngine;

namespace ALS.Tests.EditMode
{
    public class ElementStatusTests
    {
        private StatusLedger _ledger;

        [SetUp]
        public void SetUp()
        {
            _ledger = new StatusLedger();
        }

        [Test]
        public void BurnDealsTwentyDamageOverFourSecondsInHalfSecondTicks()
        {
            _ledger.Apply(DamageKind.Fire, 1f);
            Assert.IsTrue(_ledger.IsBurning);
            var total = 0;
            for (var step = 0; step < 8; step++)
            {
                total += _ledger.Tick(0.5f);
            }

            Assert.AreEqual(20, total);
            Assert.IsFalse(_ledger.IsBurning);
            Assert.AreEqual(0, _ledger.Tick(1f));
        }

        [Test]
        public void CryoStacksChillThenFreezesAtThreeStacksForTwoAndHalfSeconds()
        {
            _ledger.Apply(DamageKind.Cryo, 1f);
            Assert.AreEqual(1, _ledger.ChillStacks);
            Assert.AreEqual(0.7f, _ledger.SpeedScale, 0.001f);

            _ledger.Apply(DamageKind.Cryo, 1f);
            Assert.AreEqual(2, _ledger.ChillStacks);
            Assert.AreEqual(0.49f, _ledger.SpeedScale, 0.001f);

            _ledger.Apply(DamageKind.Cryo, 1f);
            Assert.IsTrue(_ledger.IsFrozen);
            Assert.AreEqual(0f, _ledger.SpeedScale);

            _ledger.Tick(2.4f);
            Assert.IsTrue(_ledger.IsFrozen);
            _ledger.Tick(0.2f);
            Assert.IsFalse(_ledger.IsFrozen);
            Assert.AreEqual(1f, _ledger.SpeedScale);
        }

        [Test]
        public void ShockStunsForPointFourSecondsAndQueuesChainTargets()
        {
            _ledger.Apply(DamageKind.Shock, 1f);
            Assert.IsTrue(_ledger.IsStunned);
            Assert.AreEqual(0f, _ledger.SpeedScale);
            Assert.Greater(_ledger.PendingChainTargets, 0);
            Assert.Greater(_ledger.ConsumeChainTargets(), 0);
            Assert.AreEqual(0, _ledger.PendingChainTargets);

            _ledger.Tick(0.45f);
            Assert.IsFalse(_ledger.IsStunned);
            Assert.AreEqual(1f, _ledger.SpeedScale);
        }

        [Test]
        public void AcidRaisesDamageTakenForFiveSecondsAndIntegratesWithHealth()
        {
            _ledger.Apply(DamageKind.Acid, 1f);
            Assert.IsTrue(_ledger.IsCorroded);
            Assert.AreEqual(1.3f, _ledger.DamageTakenMultiplier, 0.001f);

            var health = new Health(100);
            health.SetVulnerability(_ledger.DamageTakenMultiplier);
            health.Damage(new DamageInfo(10, false, Vector3.zero, Vector3.forward).WithKind(DamageKind.Acid));
            Assert.AreEqual(87, health.Current);

            _ledger.Tick(5.1f);
            Assert.IsFalse(_ledger.IsCorroded);
            Assert.AreEqual(1f, _ledger.DamageTakenMultiplier);
        }

        [Test]
        public void ResetClearsAllStatusesAndSurfaceFlags()
        {
            _ledger.SetWet(5f);
            _ledger.SetOiled(5f);
            _ledger.Apply(DamageKind.Fire, 1f);
            _ledger.Apply(DamageKind.Cryo, 3f);
            _ledger.Apply(DamageKind.Shock, 1f);
            _ledger.Apply(DamageKind.Acid, 1f);

            _ledger.Reset();
            Assert.IsFalse(_ledger.IsWet);
            Assert.IsFalse(_ledger.IsOiled);
            Assert.IsFalse(_ledger.IsBurning);
            Assert.IsFalse(_ledger.IsStunned);
            Assert.IsFalse(_ledger.IsCorroded);
            Assert.AreEqual(0, _ledger.PendingChainTargets);
            Assert.AreEqual(1f, _ledger.SpeedScale);
        }

        [Test]
        public void ElementCombosComputeExpectedMultipliersAndFlags()
        {
            Assert.AreEqual(1.5f, ElementCombos.ShockChainMultiplier(true), 0.001f);
            Assert.AreEqual(1f, ElementCombos.ShockChainMultiplier(false), 0.001f);
            Assert.AreEqual(2f, ElementCombos.ShatterMultiplier(true, true), 0.001f);
            Assert.AreEqual(1f, ElementCombos.ShatterMultiplier(true, false), 0.001f);
            Assert.AreEqual(1f, ElementCombos.ShatterMultiplier(false, true), 0.001f);
            Assert.IsTrue(ElementCombos.ShouldSpreadFire(true, DamageKind.Fire));
            Assert.IsFalse(ElementCombos.ShouldSpreadFire(true, DamageKind.Cryo));
            Assert.IsFalse(ElementCombos.ShouldSpreadFire(false, DamageKind.Fire));
        }
    }
}
