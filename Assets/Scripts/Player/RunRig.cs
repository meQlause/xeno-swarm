using ALS.Core;
using UnityEngine;

namespace ALS.Player
{
    public class RunRig
    {
        private static readonly Vector3 _rightElbow = new Vector3(0.75f, -0.45f, 0f);
        private static readonly Vector3 _leftElbow = new Vector3(-0.7f, -0.5f, 0.1f);

        private readonly RunPose _pose;
        private readonly ArmIk _rightArm;
        private readonly ArmIk _leftArm;
        private readonly Transform _hips;
        private readonly Transform _spine;
        private readonly Transform _chest;
        private readonly Transform _neck;
        private readonly Transform _leftFoot;
        private readonly Transform _rightFoot;
        private readonly Quaternion _chestRest;
        private readonly Quaternion _handRest;
        private Transform _muzzle;
        private Vector3 _muzzleRest;

        public RunRig(Transform body, Transform armature, RunData data)
        {
            _pose = new RunPose(data);
            _rightArm = new ArmIk(armature, ".R");
            _leftArm = new ArmIk(armature, ".L");
            _hips = BoneFinder.Find(armature, "hips");
            _spine = BoneFinder.Find(armature, "spine");
            _chest = BoneFinder.Find(armature, "chest");
            _neck = BoneFinder.Find(armature, "neck");
            _leftFoot = BoneFinder.Find(armature, "foot.L");
            _rightFoot = BoneFinder.Find(armature, "foot.R");
            var facing = Quaternion.Inverse(body.rotation);
            _chestRest = Quaternion.Inverse(facing * _chest.rotation);
            _handRest = Quaternion.Inverse(facing * _rightArm.Hand.rotation);
        }

        public RunPose Pose => _pose;

        public WeaponHoldStyle Style { get; set; }

        public void HoldMuzzle(Transform muzzle)
        {
            _muzzle = muzzle;
            _muzzleRest = muzzle.localPosition;
        }

        public void Step(RunState state, Vector3 forward, float deltaTime)
        {
            var spread = Vector3.Dot(_rightFoot.position - _leftFoot.position, forward);
            _pose.Step(state, spread, deltaTime);
        }

        public void Apply(Quaternion facing)
        {
            ReleaseMuzzle();
            if (_pose.IsResting)
            {
                return;
            }

            var aim = _rightArm.Capture();
            var support = _leftArm.Capture();
            var shotOrigin = _muzzle != null ? _muzzle.position : Vector3.zero;
            Bend(_hips, _pose.HipEuler, facing);
            Bend(_spine, _pose.SpineEuler, facing);
            Bend(_neck, _pose.HeadEuler, facing);
            Hold(aim, support);
            if (_muzzle != null)
            {
                _muzzle.position = shotOrigin;
            }
        }

        private static void Bend(Transform bone, Vector3 euler, Quaternion facing)
        {
            bone.rotation = facing * Quaternion.Euler(euler) * Quaternion.Inverse(facing) * bone.rotation;
        }

        private void Hold(HandPose aim, HandPose support)
        {
            var torso = _chest.rotation * _chestRest;
            var grip = _pose.Grip(Style);
            var lead = HandPose.Blend(aim, Carried(grip, torso), _pose.Carry);
            var follow = support.Following(aim, lead);
            var held = lead.Position + (lead.Rotation * _handRest * grip.Support);
            var elbow = Vector3.Lerp(support.Elbow, _chest.position + (torso * _leftElbow), _pose.Carry);
            _rightArm.Reach(lead);
            _leftArm.Reach(
                new HandPose(Vector3.Lerp(follow.Position, held, _pose.Support), follow.Rotation, elbow)
            );
        }

        private HandPose Carried(CarryGrip grip, Quaternion torso)
        {
            return new HandPose(
                _chest.position + (torso * grip.Hand),
                torso * Quaternion.Euler(grip.Angles) * Quaternion.Inverse(_handRest),
                _chest.position + (torso * _rightElbow)
            );
        }

        private void ReleaseMuzzle()
        {
            if (_muzzle != null)
            {
                _muzzle.localPosition = _muzzleRest;
            }
        }
    }
}
