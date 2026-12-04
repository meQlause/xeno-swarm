using ALS.Weapons;
using NUnit.Framework;
using UnityEngine;

namespace ALS.Tests.EditMode
{
    public class BoltRulesTests
    {
        [Test]
        public void UphillGroundTiltsTheFlightLineUp()
        {
            Assert.AreEqual(0.4f, BoltRules.Slope(0f, 1f, 2.5f, 0.7f), 0.0001f);
        }

        [Test]
        public void DownhillGroundTiltsTheFlightLineDown()
        {
            Assert.AreEqual(-0.2f, BoltRules.Slope(1f, 0.5f, 2.5f, 0.7f), 0.0001f);
        }

        [Test]
        public void CliffSlopeIsClamped()
        {
            Assert.AreEqual(0.7f, BoltRules.Slope(0f, 20f, 2.5f, 0.7f), 0.0001f);
            Assert.AreEqual(-0.7f, BoltRules.Slope(20f, 0f, 2.5f, 0.7f), 0.0001f);
        }

        [Test]
        public void FlightDirectionKeepsTheAimHeadingAndAddsTheSlope()
        {
            var direction = BoltRules.FlightDirection(new Vector3(0f, 0f, 2f), 1f);
            Assert.AreEqual(1f, direction.magnitude, 0.0001f);
            Assert.AreEqual(direction.y, direction.z, 0.0001f);
            Assert.AreEqual(0f, direction.x, 0.0001f);
        }

        [Test]
        public void EnemyBeforeTheBlockerIsHit()
        {
            Assert.IsTrue(BoltRules.IsEnemyFirst(0.3f, 0.6f));
            Assert.IsFalse(BoltRules.IsEnemyFirst(0.7f, 0.6f));
        }

        [Test]
        public void PiercingOnlyEnemiesStopsAtProps()
        {
            Assert.IsTrue(BoltRules.CanPierce(true, true));
            Assert.IsFalse(BoltRules.CanPierce(false, true));
            Assert.IsTrue(BoltRules.CanPierce(false, false));
        }
    }
}
