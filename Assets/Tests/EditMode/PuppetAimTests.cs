using ALS.Net;
using NUnit.Framework;
using UnityEngine;

namespace ALS.Tests.EditMode
{
    public class PuppetAimTests
    {
        private const float Step = 1f / 60f;
        private NetAvatarData _data;
        private PuppetAim _aim;

        [SetUp]
        public void CreateAim()
        {
            _data = ScriptableObject.CreateInstance<NetAvatarData>();
            _aim = new PuppetAim(_data);
        }

        [TearDown]
        public void DestroyData() => Object.DestroyImmediate(_data);

        [Test]
        public void RunningStraightAheadIsNotAiming()
        {
            _aim.Step(_data.AimAngle * 0.5f, 1f);
            Assert.IsFalse(_aim.IsAiming);
        }

        [Test]
        public void ShortTurnsDoNotRaiseTheWeapon()
        {
            _aim.Step(_data.AimAngle * 2f, _data.AimConfirmSeconds * 0.5f);
            Assert.IsFalse(_aim.IsAiming);
            _aim.Step(0f, Step);
            _aim.Step(_data.AimAngle * 2f, _data.AimConfirmSeconds * 0.6f);
            Assert.IsFalse(_aim.IsAiming);
        }

        [Test]
        public void FacingAwayFromTravelIsAiming()
        {
            _aim.Step(_data.AimAngle * 2f, _data.AimConfirmSeconds + Step);
            Assert.IsTrue(_aim.IsAiming);
        }

        [Test]
        public void AShotRaisesTheWeaponAtOnceForAWhile()
        {
            _aim.Shoot();
            Assert.IsTrue(_aim.IsAiming);
            _aim.Step(0f, _data.ShotAimSeconds + Step);
            Assert.IsFalse(_aim.IsAiming);
        }
    }
}
