using ALS.Core;
using ALS.Enemies;
using NUnit.Framework;
using UnityEngine;

namespace ALS.Tests.EditMode
{
    public class GhostRulesTests
    {
        [Test]
        public void BlendGrowsWithTimeAndStaysBelowOne()
        {
            var shortStep = GhostRules.Blend(10f, 0.01f);
            var longStep = GhostRules.Blend(10f, 0.1f);
            Assert.Greater(longStep, shortStep);
            Assert.Less(longStep, 1f);
            Assert.AreEqual(0f, GhostRules.Blend(10f, 0f), 0.0001f);
        }

        [Test]
        public void FollowMovesTowardTheTargetWithoutOvershoot()
        {
            var next = GhostRules.Follow(Vector3.zero, new Vector3(2f, 0f, 0f), 0.5f, 6f);
            Assert.AreEqual(1f, next.x, 0.0001f);
        }

        [Test]
        public void FollowTeleportsWhenFarAway()
        {
            var target = new Vector3(20f, 0f, 0f);
            Assert.AreEqual(target, GhostRules.Follow(Vector3.zero, target, 0.1f, 6f));
        }

        [Test]
        public void FollowYawTakesTheShortWayAround()
        {
            var next = GhostRules.FollowYaw(350f, 10f, 0.5f);
            Assert.AreEqual(0f, Mathf.DeltaAngle(0f, next), 0.001f);
        }

        [TestCase(true, AttackPhase.Chase, GhostState.Dying)]
        [TestCase(false, AttackPhase.WindUp, GhostState.Attacking)]
        [TestCase(false, AttackPhase.Strike, GhostState.Striking)]
        [TestCase(false, AttackPhase.Cooldown, GhostState.Moving)]
        [TestCase(false, AttackPhase.Chase, GhostState.Moving)]
        public void StateFollowsDeathAndAttackPhase(bool isDead, AttackPhase phase, GhostState expected)
        {
            Assert.AreEqual(expected, GhostRules.StateOf(isDead, false, phase));
        }

        [Test]
        public void HiddenAliensStayHiddenUntilTheyDie()
        {
            Assert.AreEqual(GhostState.Hidden, GhostRules.StateOf(false, true, AttackPhase.Chase));
            Assert.AreEqual(GhostState.Dying, GhostRules.StateOf(true, true, AttackPhase.Chase));
        }

        [Test]
        public void HiddenAliensTellBeforeTheyErupt()
        {
            Assert.AreEqual(GhostState.Telling, GhostRules.StateOf(false, true, AttackPhase.WindUp));
            Assert.AreEqual(AttackPhase.WindUp, GhostRules.PhaseOf(GhostState.Telling));
        }

        [Test]
        public void AttackingGhostShowsTheWindUpPose()
        {
            Assert.AreEqual(AttackPhase.Strike, GhostRules.PhaseOf(GhostState.Striking));
            Assert.AreEqual(AttackPhase.WindUp, GhostRules.PhaseOf(GhostState.Attacking));
            Assert.AreEqual(AttackPhase.Chase, GhostRules.PhaseOf(GhostState.Moving));
        }
    }
}
