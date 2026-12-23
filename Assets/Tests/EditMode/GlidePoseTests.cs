using ALS.Player;
using NUnit.Framework;
using UnityEngine;

namespace ALS.Tests.EditMode
{
    public class GlidePoseTests
    {
        private const float Step = 1f / 120f;
        private const float RunSpeed = 6f;
        private GlideData _data;
        private GlidePose _pose;

        [SetUp]
        public void CreatePose()
        {
            _data = ScriptableObject.CreateInstance<GlideData>();
            _pose = new GlidePose(_data);
        }

        [TearDown]
        public void DestroyData()
        {
            Object.DestroyImmediate(_data);
        }

        [Test]
        public void RisesWithinHalfASecondWithoutJumps()
        {
            var previous = 0f;
            for (var index = 0; index < 60; index++)
            {
                _pose.Step(Step, true, Vector3.back * RunSpeed);
                Assert.Less(_pose.Weight - previous, 0.08f);
                previous = _pose.Weight;
            }

            Assert.Greater(_pose.Weight, 0.95f);
            Assert.Greater(_pose.Offset.y, _data.Height - (_data.BobHeight * 2f));
        }

        [Test]
        public void ReturnsToTheGround()
        {
            Run(120, true, Vector3.back);
            Run(120, false, Vector3.forward);
            Assert.AreEqual(0f, _pose.Weight, 0.01f);
            Assert.AreEqual(0f, _pose.Offset.magnitude, 0.01f);
        }

        [Test]
        public void LeansTowardTheTravelAndCountersWithTheSpine()
        {
            Run(120, true, Vector3.back);
            var head = _pose.Lean * Vector3.up;
            Assert.Less(head.z, 0f);
            Assert.Greater(_pose.SpineEuler.x, 0f);
        }

        [Test]
        public void SwingsTheFeetAwayFromTheTravel()
        {
            Run(120, true, Vector3.right);
            var foot = Quaternion.Euler(_pose.Leg(1f).Thigh) * Vector3.down;
            Assert.Less(foot.x, 0f);
        }

        [Test]
        public void HoldsTheLegsApart()
        {
            Run(120, true, Vector3.back);
            Assert.Greater(_pose.Leg(1f).Knee, _pose.Leg(-1f).Knee);
        }

        private void Run(int steps, bool isGliding, Vector3 heading)
        {
            for (var index = 0; index < steps; index++)
            {
                _pose.Step(Step, isGliding, heading * RunSpeed);
            }
        }
    }
}
