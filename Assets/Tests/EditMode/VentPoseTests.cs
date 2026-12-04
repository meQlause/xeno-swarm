using ALS.Player;
using NUnit.Framework;
using UnityEngine;

namespace ALS.Tests.EditMode
{
    public class VentPoseTests
    {
        private const float Step = 1f / 120f;
        private PlayerFeelData _data;
        private VentPose _pose;

        [SetUp]
        public void CreatePose()
        {
            _data = ScriptableObject.CreateInstance<PlayerFeelData>();
            _pose = new VentPose(_data);
        }

        [TearDown]
        public void DestroyData()
        {
            Object.DestroyImmediate(_data);
        }

        [Test]
        public void BeginRaisesTheGunMuzzleUpAndTiltsItSideways()
        {
            _pose.Begin();
            Run(240);
            Assert.AreEqual(_data.VentPitch, _pose.ArmEuler.x, 0.5f);
            Assert.AreEqual(_data.VentRoll, _pose.ArmEuler.z, _data.VentShakeDegrees + 0.5f);
        }

        [Test]
        public void EndSnapsDownPastRestThenSettles()
        {
            _pose.Begin();
            Run(240);
            _pose.End();
            var overshoot = 0f;
            for (var index = 0; index < 120; index++)
            {
                _pose.Step(Step);
                overshoot = Mathf.Max(overshoot, _pose.ArmEuler.x);
            }

            Assert.Greater(overshoot, 1f);
            Run(600);
            Assert.AreEqual(0f, _pose.ArmEuler.x, 0.1f);
            Assert.AreEqual(0f, _pose.ArmEuler.z, 0.1f);
        }

        private void Run(int steps)
        {
            for (var index = 0; index < steps; index++)
            {
                _pose.Step(Step);
            }
        }
    }
}
