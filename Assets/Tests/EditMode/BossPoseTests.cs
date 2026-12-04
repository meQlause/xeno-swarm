using ALS.Enemies;
using NUnit.Framework;
using UnityEngine;

namespace ALS.Tests.EditMode
{
    public class BossPoseTests
    {
        private const float Step = 1f / 120f;
        private BossFeelData _data;
        private BossPose _pose;

        [SetUp]
        public void CreatePose()
        {
            _data = ScriptableObject.CreateInstance<BossFeelData>();
            _pose = new BossPose(_data);
        }

        [TearDown]
        public void DestroyData()
        {
            Object.DestroyImmediate(_data);
        }

        [Test]
        public void StompAnticipationRisesAndLeansBack()
        {
            Run(2f, BossAttack.Stomp);

            Assert.AreEqual(-12f, _pose.Pitch, 0.5f);
            Assert.AreEqual(0.5f, _pose.Lift, 0.03f);
        }

        [Test]
        public void RoarRearsUpFurtherThanStompAnticipation()
        {
            Run(2f, BossAttack.Roar);

            Assert.AreEqual(-22f, _pose.Pitch, 0.5f);
        }

        [Test]
        public void SlamDropsTheBodyAndReturnsToRest()
        {
            Run(2f, BossAttack.Stomp);
            _pose.Slam();
            var lowest = _pose.Lift;
            for (var index = 0; index < 360; index++)
            {
                _pose.Step(Step, BossAttack.Stomp);
                lowest = Mathf.Min(lowest, _pose.Lift);
            }

            Assert.Less(lowest, 0.3f);
            Assert.AreEqual(0f, _pose.Lift, 0.02f);
            Assert.AreEqual(0f, _pose.Pitch, 0.5f);
        }

        private void Run(float seconds, BossAttack attack)
        {
            for (var index = 0; index < Mathf.RoundToInt(seconds / Step); index++)
            {
                _pose.Step(Step, attack);
            }
        }
    }
}
