using UnityEngine;

namespace ALS.Player
{
    public class GlideLeg
    {
        private readonly Transform _thigh;
        private readonly Transform _shin;
        private readonly Transform _foot;
        private readonly Quaternion _thighRest;
        private readonly Quaternion _shinRest;
        private readonly Quaternion _footRest;
        private readonly float _side;

        public GlideLeg(Transform armature, string suffix, float side)
        {
            _side = side;
            _thigh = BoneFinder.Find(armature, "upper_leg" + suffix);
            _shin = BoneFinder.Find(armature, "lower_leg" + suffix);
            _foot = BoneFinder.Find(armature, "foot" + suffix);
            _thighRest = _thigh.localRotation;
            _shinRest = _shin.localRotation;
            _footRest = _foot.localRotation;
        }

        public Transform Foot => _foot;

        public void Apply(GlidePose pose, Quaternion facing)
        {
            var weight = pose.Weight;
            var angles = pose.Leg(_side);
            Settle(_thigh, _thighRest, weight);
            Settle(_shin, _shinRest, weight);
            Settle(_foot, _footRest, weight);
            Bend(_thigh, angles.Thigh * weight, facing);
            Bend(_shin, new Vector3(angles.Knee * weight, 0f, 0f), facing);
            Bend(_foot, new Vector3(angles.Foot * weight, 0f, 0f), facing);
        }

        private static void Settle(Transform bone, Quaternion rest, float weight)
        {
            bone.localRotation = Quaternion.Slerp(bone.localRotation, rest, weight);
        }

        private static void Bend(Transform bone, Vector3 euler, Quaternion facing)
        {
            bone.rotation = facing * Quaternion.Euler(euler) * Quaternion.Inverse(facing) * bone.rotation;
        }
    }
}
