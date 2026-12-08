using System;
using ALS.Weapons;
using NUnit.Framework;
using UnityEngine;

namespace ALS.Tests.EditMode
{
    public class NewHeavyRulesTests
    {
        [Test]
        public void ArcChainRulesPicksNearestUnvisitedWithinRangeAndScalesDamage()
        {
            var targets = new[] { new Vector3(10f, 0f, 0f), new Vector3(4f, 0f, 0f), new Vector3(25f, 0f, 0f) };
            var visited = new bool[targets.Length];
            var first = ArcChainRules.NextTarget(Vector3.zero, targets, visited, 12f);
            Assert.AreEqual(1, first);
            var second = ArcChainRules.NextTarget(targets[first], targets, visited, 12f);
            Assert.AreEqual(0, second);
            var third = ArcChainRules.NextTarget(targets[second], targets, visited, 12f);
            Assert.AreEqual(-1, third);
            Assert.AreEqual(1f, ArcChainRules.ChainDamageScale(0), 0.0001f);
            Assert.Less(ArcChainRules.ChainDamageScale(2), ArcChainRules.ChainDamageScale(1));
        }

        [Test]
        public void RicochetRulesReflectsFlatAndChecksBounceBudget()
        {
            var reflected = RicochetRules.ReflectFlat(new Vector3(1f, 0f, 1f), new Vector3(-1f, 0f, 0f));
            Assert.AreEqual(-0.7071f, reflected.x, 0.001f);
            Assert.AreEqual(0f, reflected.y, 0.001f);
            Assert.AreEqual(0.7071f, reflected.z, 0.001f);
            Assert.IsTrue(RicochetRules.CanBounce(1));
            Assert.IsFalse(RicochetRules.CanBounce(0));
        }

        [Test]
        public void MineFieldRulesEvictsOldestAtCapacityAndDetectsTriggerRadius()
        {
            Assert.AreEqual(0, MineFieldRules.EvictCount(4, 5));
            Assert.AreEqual(1, MineFieldRules.EvictCount(5, 5));
            Assert.AreEqual(2, MineFieldRules.EvictCount(6, 5));
            var ages = new[] { 1.2f, 4.5f, 2.8f };
            Assert.AreEqual(1, MineFieldRules.OldestIndex(ages));
            Assert.AreEqual(-1, MineFieldRules.OldestIndex(ReadOnlySpan<float>.Empty));
            Assert.IsTrue(MineFieldRules.IsTriggered(Vector3.zero, new Vector3(1f, 5f, 1f), 1.8f));
            Assert.IsFalse(MineFieldRules.IsTriggered(Vector3.zero, new Vector3(2f, 0f, 2f), 1.8f));
        }

        [Test]
        public void VortexRulesPullsTowardCenterWithoutOvershootAndComputesFalloff()
        {
            var step = VortexRules.PullStep(new Vector3(4f, 0f, 0f), Vector3.zero, 6f, 0.5f);
            Assert.AreEqual(-3f, step.x, 0.0001f);
            Assert.AreEqual(0f, step.z, 0.0001f);
            var clamped = VortexRules.PullStep(new Vector3(1f, 0f, 0f), Vector3.zero, 10f, 1f);
            Assert.AreEqual(-1f, clamped.x, 0.0001f);
            Assert.AreEqual(1f, VortexRules.FalloffWeight(0f, 5f), 0.0001f);
            Assert.AreEqual(0f, VortexRules.FalloffWeight(6f, 5f), 0.0001f);
        }

        [Test]
        public void DroneRulesOrbitsOwnerAdvancesAngleAndFindsNearestTarget()
        {
            var pos = DroneRules.OrbitPosition(new Vector3(1f, 0f, 2f), 0f, 2f, 1.5f);
            Assert.AreEqual(3f, pos.x, 0.0001f);
            Assert.AreEqual(1.5f, pos.y, 0.0001f);
            Assert.AreEqual(2f, pos.z, 0.0001f);
            var wrapped = DroneRules.AdvanceAngle(Mathf.PI * 1.5f, Mathf.PI, 1f);
            Assert.AreEqual(Mathf.PI * 0.5f, wrapped, 0.001f);
            var enemies = new[] { new Vector3(9f, 0f, 0f), new Vector3(5f, 0f, 0f), new Vector3(20f, 0f, 0f) };
            Assert.AreEqual(1, DroneRules.NearestTargetIndex(Vector3.zero, enemies, 12f));
            Assert.AreEqual(-1, DroneRules.NearestTargetIndex(Vector3.zero, enemies, 3f));
        }

        [Test]
        public void HeavyWeaponDataExposesSpecialSpecDefaults()
        {
            var data = ScriptableObject.CreateInstance<HeavyWeaponData>();
            Assert.AreEqual(0f, data.SpinUpSeconds);
            Assert.AreEqual(3, data.ChainTargets);
            Assert.AreEqual(12f, data.ChainRange);
            Assert.AreEqual(3, data.RicochetBounces);
            Assert.AreEqual(5, data.MaxActiveMines);
            Assert.AreEqual(1.8f, data.MineTriggerRadius);
            Assert.AreEqual(5f, data.VortexRadius);
            Assert.AreEqual(3f, data.VortexDuration);
            Assert.AreEqual(6f, data.VortexPullSpeed);
            Assert.AreEqual(45f, data.DroneDuration);
            Assert.AreEqual(2.2f, data.DroneOrbitRadius);
            Assert.AreEqual(12f, data.DroneRange);
            UnityEngine.Object.DestroyImmediate(data);
        }
    }
}
