using ALS.Critters;
using ALS.Feedback;
using NUnit.Framework;
using UnityEngine;

namespace ALS.Tests.EditMode
{
    public class LivingWorldPhase4Tests
    {
        [Test]
        public void ScavengerRules_CatchWithinRadiusDropsOnce()
        {
            var rules = new ScavengerRules();
            Assert.AreEqual(7f, rules.FleeSpeed, 0.001f);
            Assert.AreEqual(8, rules.ScrapAmount);
            Assert.IsFalse(rules.TryCatch(Vector3.zero, new Vector3(2f, 0f, 0f)));
            Assert.IsTrue(rules.TryCatch(Vector3.zero, new Vector3(1.5f, 0f, 0f)));
            Assert.IsTrue(rules.HasDropped);
            Assert.IsFalse(rules.IsActive);
            Assert.IsFalse(rules.TryCatch(Vector3.zero, Vector3.zero));
            Assert.AreEqual(0, rules.DropOnHit());
        }

        [Test]
        public void ScavengerRules_ShotDropsScrapOnce()
        {
            var rules = new ScavengerRules();
            Assert.AreEqual(8, rules.DropOnHit());
            Assert.IsTrue(rules.HasDropped);
            Assert.IsFalse(rules.IsActive);
            Assert.AreEqual(0, rules.DropOnHit());
        }

        [Test]
        public void ScavengerRules_TimeoutExpiresAfterSixtySeconds()
        {
            var rules = new ScavengerRules();
            rules.Tick(59f);
            Assert.IsFalse(rules.IsExpired);
            Assert.IsTrue(rules.IsActive);
            rules.Tick(1.1f);
            Assert.IsTrue(rules.IsExpired);
            Assert.IsFalse(rules.IsActive);
            Assert.AreEqual(0, rules.DropOnHit());
        }

        [Test]
        public void FlockRules_ClampsCountToSixThroughTwelve()
        {
            Assert.AreEqual(6, FlockRules.ClampMemberCount(2));
            Assert.AreEqual(9, FlockRules.ClampMemberCount(9));
            Assert.AreEqual(12, FlockRules.ClampMemberCount(25));
        }

        [Test]
        public void FlockRules_ScattersWithinEightMetersAndRegroupsAfterTenSeconds()
        {
            var rules = new FlockRules();
            var anchor = Vector3.zero;
            var near = new Vector3(7.5f, 0f, 0f);
            var far = new Vector3(15f, 0f, 0f);
            Assert.IsTrue(rules.ShouldScatter(anchor, near));
            Assert.IsFalse(rules.ShouldScatter(anchor, far));
            rules.Tick(0.1f, anchor, near);
            Assert.IsTrue(rules.IsScattered);
            var scatteredDist = FlatDistance(anchor, rules.ComputeTarget(anchor, 0, 8, 1f));
            rules.Tick(5f, anchor, far);
            Assert.IsTrue(rules.IsScattered);
            rules.Tick(5.1f, anchor, far);
            Assert.IsFalse(rules.IsScattered);
            var regroupedDist = FlatDistance(anchor, rules.ComputeTarget(anchor, 0, 8, 11f));
            Assert.Greater(scatteredDist, regroupedDist);
        }

        [Test]
        public void AmbientTimer_RespectsPeriodJitterAndRandomStartOffset()
        {
            var baseSteam = AmbientTimer.DefaultPeriodFor(AmbientKind.SteamVent);
            var timerOne = new AmbientTimer(baseSteam, 11);
            var timerTwo = new AmbientTimer(baseSteam, 29);
            Assert.AreNotEqual(timerOne.Pulse01, timerTwo.Pulse01);
            for (var seed = 1; seed <= 25; seed++)
            {
                var timer = new AmbientTimer(baseSteam, seed);
                var minPeriod = (baseSteam * (1f - AmbientTimer.VarianceFraction)) - 0.001f;
                var maxPeriod = (baseSteam * (1f + AmbientTimer.VarianceFraction)) + 0.001f;
                Assert.GreaterOrEqual(timer.Period, minPeriod);
                Assert.LessOrEqual(timer.Period, maxPeriod);
            }
        }

        [Test]
        public void AmbientTimer_TriggersBurstsAndContinuousPulse()
        {
            var timer = new AmbientTimer(AmbientTimer.DefaultPeriodFor(AmbientKind.SparkingCable), 7);
            var triggers = 0;
            for (var step = 0; step < 50; step++)
            {
                if (timer.Tick(0.25f))
                {
                    triggers++;
                }

                Assert.GreaterOrEqual(timer.Pulse01, 0f);
                Assert.LessOrEqual(timer.Pulse01, 1f);
            }

            Assert.GreaterOrEqual(triggers, 2);
        }

        [Test]
        public void AmbientScatterRules_IsDeterministicBoundedAndNonSymmetric()
        {
            var area = new Bounds(new Vector3(10f, 0f, -5f), new Vector3(40f, 0f, 30f));
            var first = AmbientScatterRules.Scatter(area, 42, AmbientKind.DriftingSpores);
            var second = AmbientScatterRules.Scatter(area, 42, AmbientKind.DriftingSpores);
            Assert.AreEqual(first.Length, second.Length);
            for (var seed = -10; seed < 20; seed++)
            {
                var sample = AmbientScatterRules.Scatter(area, seed, AmbientKind.SmokeColumn);
                Assert.GreaterOrEqual(sample.Length, 6);
                Assert.LessOrEqual(sample.Length, 14);
            }

            for (var index = 0; index < first.Length; index++)
            {
                Assert.AreEqual(first[index].Position, second[index].Position);
                Assert.AreEqual(first[index].Kind, second[index].Kind);
                Assert.IsTrue(area.Contains(first[index].Position));
            }

            Assert.AreNotEqual(first[0].Position.x, first[1].Position.x);
            Assert.AreNotEqual(first[0].Position.z, first[1].Position.z);
        }

        private static float FlatDistance(Vector3 first, Vector3 second)
        {
            return Vector2.Distance(new Vector2(first.x, first.z), new Vector2(second.x, second.z));
        }
    }
}
