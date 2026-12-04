using ALS.Critters;
using NUnit.Framework;
using UnityEngine;

namespace ALS.Tests.EditMode
{
    public class CritterRulesTests
    {
        [Test]
        public void OrbitPosition_StaysOnRadiusAroundCenter()
        {
            var center = new Vector3(2f, 3f, 4f);
            var point = CritterRules.OrbitPosition(center, 5f, 1.1f);
            Assert.AreEqual(
                5f,
                Vector3.Distance(new Vector3(center.x, 0f, center.z), new Vector3(point.x, 0f, point.z)),
                0.001f
            );
            Assert.AreEqual(center.y, point.y);
        }

        [Test]
        public void Bob_PeaksAtAmplitude()
        {
            Assert.AreEqual(0.3f, CritterRules.Bob(0.3f, 2f, Mathf.PI / 4f), 0.001f);
            Assert.AreEqual(0f, CritterRules.Bob(0.3f, 2f, 0f), 0.001f);
        }

        [Test]
        public void IsThreatened_UsesFlatDistance()
        {
            var self = Vector3.zero;
            Assert.IsTrue(CritterRules.IsThreatened(self, new Vector3(3f, 9f, 0f), 5f));
            Assert.IsFalse(CritterRules.IsThreatened(self, new Vector3(6f, 0f, 0f), 5f));
        }

        [Test]
        public void FleeDirection_PointsAwayFlat()
        {
            var direction = CritterRules.FleeDirection(new Vector3(0f, 1f, 0f), new Vector3(3f, 5f, 0f));
            Assert.AreEqual(-1f, direction.x, 0.001f);
            Assert.AreEqual(0f, direction.y);
        }

        [Test]
        public void FleeDirection_OnSamePointStillReturnsUnitVector()
        {
            Assert.AreEqual(1f, CritterRules.FleeDirection(Vector3.one, Vector3.one).magnitude, 0.001f);
        }

        [Test]
        public void WanderPoint_StaysInsideRadius()
        {
            var home = new Vector3(1f, 0f, 1f);
            var point = CritterRules.WanderPoint(home, 6f, 0.37f, 1f);
            Assert.AreEqual(6f, Vector3.Distance(home, point), 0.001f);
            Assert.AreEqual(home, CritterRules.WanderPoint(home, 6f, 0.5f, 0f));
        }

        [Test]
        public void FleeTimer_KeepsFleeingUntilCalmElapses()
        {
            var timer = new FleeTimer(2f);
            timer.Tick(0.1f, true);
            Assert.IsTrue(timer.IsFleeing);
            timer.Tick(1.5f, false);
            Assert.IsTrue(timer.IsFleeing);
            timer.Tick(1f, false);
            Assert.IsFalse(timer.IsFleeing);
        }

        [Test]
        public void FleeTimer_RenewsWhileThreatened()
        {
            var timer = new FleeTimer(1f);
            timer.Tick(0.1f, true);
            timer.Tick(0.9f, false);
            timer.Tick(0.1f, true);
            timer.Tick(0.9f, false);
            Assert.IsTrue(timer.IsFleeing);
        }
    }
}
