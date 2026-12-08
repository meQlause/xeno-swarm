using ALS.Combat;
using ALS.Map;
using NUnit.Framework;
using UnityEngine;

namespace ALS.Tests.EditMode
{
    public class HazardRulesTests
    {
        private static readonly HazardCone _cone = new HazardCone(30f, 5f);

        [Test]
        public void PointInFrontInsideRangeIsInCone()
        {
            Assert.IsTrue(HazardRules.InCone(Vector3.zero, Vector3.forward, new Vector3(0.5f, 0f, 3f), _cone));
        }

        [Test]
        public void PointBesideIsOutsideCone()
        {
            Assert.IsFalse(HazardRules.InCone(Vector3.zero, Vector3.forward, new Vector3(3f, 0f, 1f), _cone));
        }

        [Test]
        public void PointBeyondRangeIsOutsideCone()
        {
            Assert.IsFalse(HazardRules.InCone(Vector3.zero, Vector3.forward, new Vector3(0f, 0f, 6f), _cone));
        }

        [Test]
        public void PointAtOriginIsInCone()
        {
            Assert.IsTrue(HazardRules.InCone(Vector3.zero, Vector3.forward, Vector3.zero, _cone));
        }

        [Test]
        public void ShrapnelAtPointBlankHitsAllShards()
        {
            Assert.AreEqual(6, HazardRules.ShrapnelHits(0f, 5f, 6));
        }

        [Test]
        public void ShrapnelFallsOffWithDistance()
        {
            Assert.AreEqual(3, HazardRules.ShrapnelHits(2.5f, 5f, 6));
        }

        [Test]
        public void ShrapnelAtRangeEdgeStillHitsOnce()
        {
            Assert.AreEqual(1, HazardRules.ShrapnelHits(5f, 5f, 6));
        }

        [Test]
        public void CapacitorIsStrongerInWater()
        {
            Assert.AreEqual(30, HazardRules.CapacitorDamage(30, false, 1.5f));
            Assert.AreEqual(45, HazardRules.CapacitorDamage(30, true, 1.5f));
        }

        [Test]
        public void TickDamageScalesWithInterval()
        {
            Assert.AreEqual(4, HazardRules.TickDamage(8, 0.5f));
            Assert.AreEqual(1, HazardRules.TickDamage(1, 0.1f));
        }

        [Test]
        public void LaunchVelocityCoversTheDistanceInTheGivenTime()
        {
            var velocity = HazardRules.LaunchVelocity(Vector3.zero, new Vector3(7f, 3f, 0f), 0.7f);
            Assert.AreEqual(10f, velocity.x, 0.001f);
            Assert.AreEqual(0f, velocity.y, 0.001f);
        }

        [Test]
        public void HealingFruitRestoresTwentyPercent()
        {
            Assert.AreEqual(30, HealRules.Amount(150, 0.2f));
        }
    }
}
