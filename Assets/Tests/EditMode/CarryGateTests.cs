using ALS.Player;
using NUnit.Framework;
using UnityEngine;

namespace ALS.Tests.EditMode
{
    public class CarryGateTests
    {
        private const float Step = 1f / 60f;
        private const float RunSpeed = 6f;
        private RunData _data;
        private CarryGate _gate;

        [SetUp]
        public void CreateGate()
        {
            _data = ScriptableObject.CreateInstance<RunData>();
            _gate = new CarryGate(_data);
        }

        [TearDown]
        public void DestroyData() => Object.DestroyImmediate(_data);

        [Test]
        public void LowersTheWeaponAsSoonAsTheRunStarts()
        {
            _gate.Step(Running(false), Step);
            Assert.IsTrue(_gate.IsCarrying);
        }

        [Test]
        public void StandingStillKeepsTheAimPose()
        {
            _gate.Step(Standing(), Step);
            Assert.IsFalse(_gate.IsCarrying);
        }

        [Test]
        public void AimingRaisesTheWeaponInTheSameStep()
        {
            _gate.Step(Running(false), Step);
            _gate.Step(Running(true), Step);
            Assert.IsFalse(_gate.IsCarrying);
        }

        [Test]
        public void BusyHandsEndTheCarry()
        {
            _gate.Step(Running(false), Step);
            _gate.Step(new RunState(Vector3.forward * RunSpeed, false, true, true), Step);
            Assert.IsFalse(_gate.IsCarrying);
        }

        [Test]
        public void QuickAimTapsNeverLowerTheWeapon()
        {
            for (var tap = 0; tap < 6; tap++)
            {
                _gate.Step(Running(true), Step);
                _gate.Step(Running(false), _data.ReturnSeconds * 0.6f);
                Assert.IsFalse(_gate.IsCarrying);
            }
        }

        [Test]
        public void CarryReturnsAfterTheCalmTime()
        {
            _gate.Step(Running(true), Step);
            _gate.Step(Running(false), _data.ReturnSeconds + Step);
            Assert.IsTrue(_gate.IsCarrying);
        }

        [Test]
        public void ShortStopsKeepTheCarryAndLongOnesEndIt()
        {
            _gate.Step(Running(false), Step);
            _gate.Step(Standing(), _data.RestSeconds * 0.5f);
            Assert.IsTrue(_gate.IsCarrying);
            _gate.Step(Standing(), _data.RestSeconds);
            Assert.IsFalse(_gate.IsCarrying);
        }

        private static RunState Running(bool isAiming)
        {
            return new RunState(Vector3.forward * RunSpeed, isAiming, false, true);
        }

        private static RunState Standing() => new RunState(Vector3.zero, false, false, true);
    }
}
