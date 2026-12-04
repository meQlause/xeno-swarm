using ALS.Player;
using NUnit.Framework;
using UnityEngine;

namespace ALS.Tests.EditMode
{
    public class BodyPoseTests
    {
        private const float Step = 1f / 120f;
        private PlayerFeelData _data;
        private BodyPose _pose;

        [SetUp]
        public void CreatePose()
        {
            _data = ScriptableObject.CreateInstance<PlayerFeelData>();
            _pose = new BodyPose(_data);
        }

        [TearDown]
        public void DestroyData()
        {
            Object.DestroyImmediate(_data);
        }

        [Test]
        public void RecoilKicksBackFourCentimetresAndPitchesUp()
        {
            _pose.Recoil();
            var deepest = 0f;
            var pitch = 0f;
            for (var index = 0; index < 240; index++)
            {
                _pose.Step(Step, new PoseInput(Vector3.zero, 0f));
                deepest = Mathf.Min(deepest, _pose.SpineOffset.z);
                pitch = Mathf.Min(pitch, _pose.SpineEuler.x);
            }

            Assert.AreEqual(-0.04f, deepest, 0.004f);
            Assert.AreEqual(-5f, pitch, 0.5f);
            Assert.Less(Mathf.Abs(_pose.SpineOffset.z), 0.001f);
        }

        [Test]
        public void LeansIntoForwardAcceleration()
        {
            for (var index = 0; index < 240; index++)
            {
                _pose.Step(Step, new PoseInput(Vector3.forward * 40f, 0f));
            }

            Assert.AreEqual(10f, _pose.LeanEuler.x, 0.3f);
        }

        [Test]
        public void LeanBanksAgainstSidewaysAcceleration()
        {
            for (var index = 0; index < 240; index++)
            {
                _pose.Step(Step, new PoseInput(Vector3.right * 40f, 0f));
            }

            Assert.AreEqual(-10f, _pose.LeanEuler.z, 0.3f);
        }

        [Test]
        public void FlinchPushesSpineAlongTheHitThenRecovers()
        {
            _pose.Flinch(Vector3.forward);
            var peak = 0f;
            for (var index = 0; index < 600; index++)
            {
                _pose.Step(Step, new PoseInput(Vector3.zero, 0f));
                peak = Mathf.Max(peak, _pose.SpineEuler.x);
            }

            Assert.AreEqual(10f, peak, 1f);
            Assert.Less(Mathf.Abs(_pose.SpineEuler.x), 0.1f);
        }

        [Test]
        public void YawLagsBehindAnInstantTurn()
        {
            _pose.SnapYaw(0f);
            _pose.Step(Step, new PoseInput(Vector3.zero, 90f));
            Assert.Less(_pose.YawOffset, -80f);
            for (var index = 0; index < 600; index++)
            {
                _pose.Step(Step, new PoseInput(Vector3.zero, 90f));
            }

            Assert.AreEqual(0f, _pose.YawOffset, 0.5f);
        }

        [Test]
        public void LandingSquashesThenSettlesBackToRest()
        {
            _pose.OnPhase(DodgePhase.Landing);
            Assert.AreEqual(_data.SquashScale, _pose.Scale);
            _pose.OnPhase(DodgePhase.Cooldown);
            for (var index = 0; index < 600; index++)
            {
                _pose.Step(Step, new PoseInput(Vector3.zero, 0f));
            }

            Assert.AreEqual(1f, _pose.Scale.y, 0.01f);
        }

        [Test]
        public void PlantingCrouchesAndStaysLowUntilReleased()
        {
            _pose.OnPlant(true);
            _pose.OnPhase(DodgePhase.Cooldown);
            for (var index = 0; index < 600; index++)
            {
                _pose.Step(Step, new PoseInput(Vector3.zero, 0f));
            }

            Assert.AreEqual(_data.PlantScale.y, _pose.Scale.y, 0.01f);
            _pose.OnPlant(false);
            for (var index = 0; index < 600; index++)
            {
                _pose.Step(Step, new PoseInput(Vector3.zero, 0f));
            }

            Assert.AreEqual(1f, _pose.Scale.y, 0.01f);
        }
    }
}
