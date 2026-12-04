using ALS.Enemies;
using NUnit.Framework;
using UnityEngine;

namespace ALS.Tests.EditMode
{
    public class CrawlerPoseTests
    {
        private const float Step = 1f / 120f;
        private const float WindUp = 0.4f;
        private CrawlerFeelData _data;
        private CrawlerPose _pose;

        [SetUp]
        public void CreatePose()
        {
            _data = ScriptableObject.CreateInstance<CrawlerFeelData>();
            _pose = new CrawlerPose(_data, WindUp);
            _pose.Begin();
        }

        [TearDown]
        public void DestroyData()
        {
            Object.DestroyImmediate(_data);
        }

        [Test]
        public void SettlesToRestAndStopsMovingAfterPunchAndEmerge()
        {
            Assert.IsTrue(_pose.IsMoving);
            _pose.Punch(false);
            Run(2f, AttackPhase.Chase);

            Assert.IsFalse(_pose.IsMoving);
            Assert.AreEqual(Vector3.zero, _pose.Offset);
        }

        [Test]
        public void EmergesFromBelowWithOvershootAndSettles()
        {
            var lowest = 0f;
            var highest = 0f;
            for (var index = 0; index < 240; index++)
            {
                _pose.Step(Step, 0f, AttackPhase.Chase);
                lowest = Mathf.Min(lowest, _pose.Offset.y);
                highest = Mathf.Max(highest, _pose.Offset.y);
            }

            Assert.Less(lowest, -0.5f);
            Assert.Greater(highest, 0.02f);
            Assert.Less(Mathf.Abs(_pose.Offset.y), 0.005f);
        }

        [Test]
        public void WindUpBacksOffTwentyCentimetres()
        {
            Run(WindUp, AttackPhase.WindUp);

            Assert.AreEqual(-0.2f, _pose.Offset.z, 0.02f);
        }

        [Test]
        public void StrikeLungesSixtyCentimetresThenRecovers()
        {
            Run(5f, AttackPhase.Chase);
            Run(WindUp, AttackPhase.WindUp);
            _pose.Step(Step, 0f, AttackPhase.Strike);
            var furthest = 0f;
            for (var index = 0; index < 120; index++)
            {
                _pose.Step(Step, 0f, AttackPhase.Cooldown);
                furthest = Mathf.Max(furthest, _pose.Offset.z);
            }

            Assert.AreEqual(0.6f, furthest, 0.05f);
            Assert.AreEqual(0f, _pose.Offset.z, 0.01f);
        }

        [Test]
        public void PunchScalesToOnePointFifteenAndBack()
        {
            Run(5f, AttackPhase.Chase);
            _pose.Punch(false);
            var peak = 0f;
            for (var index = 0; index < 240; index++)
            {
                _pose.Step(Step, 0f, AttackPhase.Chase);
                peak = Mathf.Max(peak, _pose.Scale.x);
            }

            Assert.AreEqual(1.15f, peak, 0.02f);
            Assert.AreEqual(1f, _pose.Scale.x, 0.005f);
        }

        [Test]
        public void CritPunchIsTwiceAsStrong()
        {
            Run(5f, AttackPhase.Chase);
            _pose.Punch(true);
            var peak = 0f;
            for (var index = 0; index < 240; index++)
            {
                _pose.Step(Step, 0f, AttackPhase.Chase);
                peak = Mathf.Max(peak, _pose.Scale.x);
            }

            Assert.AreEqual(1.3f, peak, 0.03f);
        }

        [Test]
        public void RollBanksIntoTurnAndCapsAtTwelveDegrees()
        {
            Run(2f, AttackPhase.Chase, 720f);

            Assert.AreEqual(-12f, _pose.RollDegrees, 0.3f);
            Run(2f, AttackPhase.Chase, -720f);
            Assert.AreEqual(12f, _pose.RollDegrees, 0.3f);
        }

        [Test]
        public void LaunchRisesAlongHitDirectionAndSpinsForTheLaunchTime()
        {
            Run(5f, AttackPhase.Chase);
            _pose.Launch(Vector3.forward);
            Run(0.3f, AttackPhase.Chase);

            Assert.Greater(_pose.Offset.z, 0.4f);
            Assert.Greater(_pose.Offset.y, 0.3f);
            Assert.AreEqual(720f * 0.15f, _pose.SpinDegrees, 0.5f);
            _pose.Land();
            Run(Step, AttackPhase.Chase);
            Assert.AreEqual(0f, _pose.Offset.z, 0.01f);
            Assert.AreEqual(0f, _pose.SpinDegrees);
        }

        private void Run(float seconds, AttackPhase phase, float yawRate = 0f)
        {
            for (var index = 0; index < Mathf.RoundToInt(seconds / Step); index++)
            {
                _pose.Step(Step, yawRate, phase);
            }
        }
    }
}
