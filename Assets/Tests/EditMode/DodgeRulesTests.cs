using ALS.Player;
using NUnit.Framework;
using UnityEngine;

namespace ALS.Tests.EditMode
{
    public class DodgeRulesTests
    {
        [Test]
        public void ArcPeaksAtPeakHeightInTheMiddle()
        {
            Assert.AreEqual(1.2f, DodgeRules.ArcHeight(0.5f, 1.2f), 0.0001f);
            Assert.AreEqual(0f, DodgeRules.ArcHeight(0f, 1.2f), 0.0001f);
            Assert.AreEqual(0f, DodgeRules.ArcHeight(1f, 1.2f), 0.0001f);
        }

        [Test]
        public void ArcIsSymmetric()
        {
            Assert.AreEqual(DodgeRules.ArcHeight(0.2f, 1f), DodgeRules.ArcHeight(0.8f, 1f), 0.0001f);
        }

        [Test]
        public void RollTurnsAFullCircleEasedAtBothEnds()
        {
            Assert.AreEqual(0f, DodgeRules.RollAngle(0f), 0.0001f);
            Assert.AreEqual(180f, DodgeRules.RollAngle(0.5f), 0.0001f);
            Assert.AreEqual(360f, DodgeRules.RollAngle(1f), 0.0001f);
            Assert.Less(DodgeRules.RollAngle(0.25f), 90f);
        }

        [Test]
        public void TuckEasesInHoldsAndEasesOut()
        {
            Assert.AreEqual(1f, DodgeRules.TuckScale(0f, 0.75f, 0.2f), 0.0001f);
            Assert.AreEqual(0.75f, DodgeRules.TuckScale(0.5f, 0.75f, 0.2f), 0.0001f);
            Assert.AreEqual(1f, DodgeRules.TuckScale(1f, 0.75f, 0.2f), 0.0001f);
            Assert.AreEqual(DodgeRules.TuckScale(0.1f, 0.75f, 0.2f), DodgeRules.TuckScale(0.9f, 0.75f, 0.2f), 0.0001f);
        }

        [Test]
        public void StickDirectionWinsWhenPushed()
        {
            var direction = DodgeRules.ResolveDirection(new Vector3(1f, 0f, 0f), Vector3.forward, 0.3f);
            Assert.AreEqual(Vector3.right, direction);
        }

        [Test]
        public void FallsBackToFacingWhenStickIsIdle()
        {
            var direction = DodgeRules.ResolveDirection(new Vector3(0.1f, 0f, 0f), new Vector3(0f, 0.5f, 2f), 0.3f);
            Assert.AreEqual(Vector3.forward, direction);
        }
    }
}
