using ALS.Enemies;
using NUnit.Framework;
using UnityEngine;

namespace ALS.Tests.EditMode
{
    public class CrawlerLocomotionTests
    {
        private const float Step = 0.02f;
        private CrawlerFeelData _feel;
        private CrawlerLocomotion _locomotion;

        [SetUp]
        public void CreateLocomotion()
        {
            _feel = ScriptableObject.CreateInstance<CrawlerFeelData>();
            _locomotion = new CrawlerLocomotion(_feel, 360f, 0.5f, 0.06f);
        }

        [TearDown]
        public void DestroyFeel()
        {
            Object.DestroyImmediate(_feel);
        }

        [Test]
        public void VelocityFlipTakesTimeBecauseAccelerationIsLimited()
        {
            var forward = Vector3.forward * 5f;
            for (var index = 0; index < 50; index++)
            {
                _locomotion.Advance(Step, forward);
            }

            var afterOne = _locomotion.Advance(Step, -forward);

            Assert.Greater(afterOne.z, 4f);
            for (var index = 0; index < 30; index++)
            {
                _locomotion.Advance(Step, -forward);
            }

            Assert.AreEqual(-5f, _locomotion.Velocity.z, 0.01f);
        }

        [Test]
        public void StaggerCutsSpeedToFortyPercentForOneTenthAndAHalfSecond()
        {
            _locomotion.Hit(Vector3.forward);
            for (var index = 0; index < 6; index++)
            {
                _locomotion.Advance(Step, Vector3.forward * 5f);
            }

            Assert.AreEqual(2f, _locomotion.Velocity.z, 0.01f);
            for (var index = 0; index < 20; index++)
            {
                _locomotion.Advance(Step, Vector3.forward * 5f);
            }

            Assert.AreEqual(5f, _locomotion.Velocity.z, 0.01f);
        }

        [Test]
        public void PushCoversItsDistanceInPushSecondsThenStops()
        {
            _locomotion.Push(Vector3.forward * 3f);
            var travelled = Vector3.zero;
            for (var index = 0; index < 25; index++)
            {
                travelled += _locomotion.KickStep(Step);
            }

            Assert.AreEqual(3f, travelled.z, 0.05f);
            Assert.AreEqual(Vector3.zero, _locomotion.KickStep(Step));
        }

        [Test]
        public void HitStillKicksTheKnockbackDistance()
        {
            _locomotion.Hit(Vector3.forward);
            var travelled = Vector3.zero;
            for (var index = 0; index < 10; index++)
            {
                travelled += _locomotion.KickStep(Step);
            }

            Assert.AreEqual(0.5f, travelled.z, 0.01f);
        }

        [Test]
        public void TurnIsCappedAtTurnSpeedAndReportsYawRate()
        {
            var body = new GameObject("Body").transform;

            var rate = _locomotion.Turn(body, Vector3.back, 0.1f);

            Assert.AreEqual(360f, Mathf.Abs(rate), 0.5f);
            Assert.AreEqual(36f, Mathf.Abs(Mathf.DeltaAngle(0f, body.eulerAngles.y)), 0.5f);
            Object.DestroyImmediate(body.gameObject);
        }
    }
}
