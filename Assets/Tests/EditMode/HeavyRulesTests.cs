using ALS.Weapons;
using NUnit.Framework;
using UnityEngine;

namespace ALS.Tests.EditMode
{
    public class HeavyRulesTests
    {
        [Test]
        public void RefillCostScalesWithMissingAmmoAndNeverRoundsToFree()
        {
            Assert.AreEqual(0, AmmoPricing.RefillCost(0, 100, 60));
            Assert.AreEqual(30, AmmoPricing.RefillCost(50, 100, 60));
            Assert.AreEqual(60, AmmoPricing.RefillCost(100, 100, 60));
            Assert.AreEqual(1, AmmoPricing.RefillCost(1, 1000, 60));
        }

        [Test]
        public void ChargeFiresAtFullChargeAndResetsWhenReleased()
        {
            var charge = new ChargeTimer();
            Assert.IsFalse(charge.Tick(0.5f, true, 1f));
            Assert.AreEqual(0.5f, charge.Progress(1f), 0.0001f);
            Assert.IsFalse(charge.Tick(0.4f, false, 1f));
            Assert.AreEqual(0f, charge.Progress(1f));
            Assert.IsFalse(charge.Tick(0.9f, true, 1f));
            Assert.IsTrue(charge.Tick(0.2f, true, 1f));
            Assert.AreEqual(0f, charge.Progress(1f));
        }

        [Test]
        public void LobLandsAtTheRangeAfterTheFlightTime()
        {
            var velocity = LobRules.LaunchVelocity(new Vector3(0f, 5f, 2f), 14f, 0.8f, 20f);
            Assert.AreEqual(0f, velocity.x, 0.0001f);
            Assert.AreEqual(14f / 0.8f, velocity.z, 0.0001f);
            Assert.AreEqual(0f, (velocity.y * 0.8f) - (0.5f * 20f * 0.64f), 0.0001f);
        }

        [Test]
        public void ConeContainsPointsInRangeAndAngleOnTheGroundPlane()
        {
            var cone = new Cone(Vector3.zero, Vector3.forward, 5f, 20f);
            Assert.IsTrue(cone.Contains(new Vector3(0f, 3f, 4f)));
            Assert.IsTrue(cone.Contains(new Vector3(1f, 0f, 4f)));
            Assert.IsFalse(cone.Contains(new Vector3(3f, 0f, 3f)));
            Assert.IsFalse(cone.Contains(new Vector3(0f, 0f, 6f)));
            Assert.IsFalse(cone.Contains(new Vector3(0f, 0f, -2f)));
            Assert.IsTrue(cone.Contains(Vector3.zero));
        }

        [Test]
        public void PickupNeedsToBeArmedBeforeItCanBeTouchedAndRearmsByWalkingAway()
        {
            Assert.IsFalse(HeavyPickupRules.IsTouching(false, 0.5f, 1.2f));
            Assert.IsTrue(HeavyPickupRules.IsTouching(true, 0.5f, 1.2f));
            Assert.IsFalse(HeavyPickupRules.IsArmed(false, 1f, 2.4f));
            Assert.IsTrue(HeavyPickupRules.IsArmed(false, 3f, 2.4f));
            Assert.IsTrue(HeavyPickupRules.IsArmed(true, 0f, 2.4f));
        }
    }
}
