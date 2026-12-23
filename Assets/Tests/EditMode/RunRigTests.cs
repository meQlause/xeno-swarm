using System.Collections.Generic;
using ALS.Core;
using ALS.Player;
using NUnit.Framework;
using UnityEngine;

namespace ALS.Tests.EditMode
{
    public class RunRigTests
    {
        private const float Step = 1f / 60f;
        private const float Tolerance = 0.002f;
        private readonly List<Object> _created = new List<Object>();
        private RunData _data;
        private Transform _body;
        private Transform _muzzle;
        private RunRig _rig;

        [SetUp]
        public void CreateRig()
        {
            _data = PlayerTestRig.CreateFeel(_created).Run;
            var root = new GameObject("Body");
            _created.Add(root);
            _body = root.transform;
            PlayerTestRig.AddBones(_body);
            _muzzle = new GameObject("Muzzle").transform;
            _muzzle.SetParent(Bone("hand.R"), false);
            _muzzle.localPosition = Vector3.forward * 0.5f;
            _rig = new RunRig(_body, _body, _data);
            _rig.HoldMuzzle(_muzzle);
        }

        [TearDown]
        public void DestroyRig()
        {
            _created.ForEach(Object.DestroyImmediate);
            _created.Clear();
        }

        [Test]
        public void BusyHandsAtRestLeaveThePoseAlone()
        {
            var hand = Bone("hand.R").position;
            StepFor(1f, new RunState(Vector3.zero, false, true, true));
            _rig.Apply(_body.rotation);
            Assert.IsTrue(_rig.Pose.IsResting);
            Assert.AreEqual(0f, Vector3.Distance(hand, Bone("hand.R").position), Tolerance);
        }

        [TestCase(WeaponHoldStyle.OneHand)]
        [TestCase(WeaponHoldStyle.TwoHandRifle)]
        [TestCase(WeaponHoldStyle.HipHeavy)]
        [TestCase(WeaponHoldStyle.ShoulderMount)]
        [TestCase(WeaponHoldStyle.TechBraced)]
        public void RunningBringsBothHandsToTheCarriedWeapon(WeaponHoldStyle style)
        {
            var aimed = Bone("hand.R").position;
            var shotOrigin = _muzzle.position;
            _rig.Style = style;
            StepFor(1f, Running(false));
            _rig.Apply(_body.rotation);
            var support = Vector3.Distance(Bone("hand.L").position, Bone("hand.R").position);
            Assert.AreEqual(1f, _rig.Pose.Carry, Tolerance);
            Assert.Greater(Vector3.Distance(aimed, Bone("hand.R").position), 0.05f);
            Assert.AreEqual(_data.GripFor(style).Support.magnitude, support, Tolerance);
            Assert.AreEqual(0f, Vector3.Distance(shotOrigin, _muzzle.position), Tolerance);
        }

        [Test]
        public void AimingPutsTheGunHandBackBeforeATenthOfASecond()
        {
            var aimed = Bone("hand.R").position;
            StepFor(1f, Running(false));
            StepFor(_data.RaiseSeconds + Step, Running(true));
            _rig.Apply(_body.rotation);
            Assert.Less(_data.RaiseSeconds, 0.1f);
            Assert.AreEqual(0f, Vector3.Distance(aimed, Bone("hand.R").position), Tolerance);
        }

        [Test]
        public void ReleasedMuzzleReturnsToItsPlaceOnTheWeapon()
        {
            var place = _muzzle.localPosition;
            StepFor(1f, Running(false));
            _rig.Apply(_body.rotation);
            StepFor(2f, new RunState(Vector3.zero, false, false, true));
            _rig.Apply(_body.rotation);
            Assert.AreEqual(0f, Vector3.Distance(place, _muzzle.localPosition), Tolerance);
        }

        [Test]
        public void RunningLeansTheChestAndKeepsTheHeadCalmer()
        {
            StepFor(1f, Running(false));
            Assert.AreEqual(_data.LeanDegrees, _rig.Pose.SpineEuler.x, Tolerance);
            Assert.AreEqual(-_data.LeanDegrees * _data.HeadSteady, _rig.Pose.HeadEuler.x, Tolerance);
            StepFor(1f, Running(true));
            Assert.AreEqual(_data.LeanDegrees * _data.AimSwayScale, _rig.Pose.SpineEuler.x, Tolerance);
        }

        [Test]
        public void StandingStillKeepsTheGunHandOnAim()
        {
            var hand = Bone("hand.R").position;
            StepFor(1f, new RunState(Vector3.zero, false, false, true));
            _rig.Apply(_body.rotation);
            Assert.AreEqual(0f, Vector3.Distance(hand, Bone("hand.R").position), Tolerance);
        }

        private static RunState Running(bool isAiming)
        {
            return new RunState(Vector3.forward * 6f, isAiming, false, true);
        }

        private Transform Bone(string name) => BoneFinder.Find(_body, name);

        private void StepFor(float seconds, RunState state)
        {
            for (var elapsed = 0f; elapsed < seconds; elapsed += Step)
            {
                _rig.Step(state, _body.forward, Step);
            }
        }
    }
}
