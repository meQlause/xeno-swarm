using UnityEngine;

namespace ALS.Player
{
    public class ArmIk
    {
        private const float MaxStretch = 0.995f;

        private readonly Transform _upper;
        private readonly Transform _lower;
        private readonly Transform _hand;

        public ArmIk(Transform armature, string suffix)
        {
            _upper = BoneFinder.Find(armature, "upper_arm" + suffix);
            _lower = BoneFinder.Find(armature, "lower_arm" + suffix);
            _hand = BoneFinder.Find(armature, "hand" + suffix);
        }

        public Transform Hand => _hand;

        public HandPose Capture() => new HandPose(_hand.position, _hand.rotation, _lower.position);

        public void Reach(HandPose target)
        {
            var shoulder = _upper.position;
            var upperLength = Vector3.Distance(shoulder, _lower.position);
            var lowerLength = Vector3.Distance(_lower.position, _hand.position);
            var toTarget = target.Position - shoulder;
            var distance = Mathf.Clamp(
                toTarget.magnitude,
                Mathf.Abs(upperLength - lowerLength) / MaxStretch,
                (upperLength + lowerLength) * MaxStretch
            );
            var forward = toTarget.normalized;
            var along =
                ((distance * distance) + (upperLength * upperLength) - (lowerLength * lowerLength)) / (2f * distance);
            var aside = Mathf.Sqrt(Mathf.Max(0f, (upperLength * upperLength) - (along * along)));
            var bend = Vector3.ProjectOnPlane(target.Elbow - shoulder, forward).normalized;
            Aim(_upper, _lower.position, shoulder + (forward * along) + (bend * aside));
            Aim(_lower, _hand.position, shoulder + (forward * distance));
            _hand.rotation = target.Rotation;
        }

        private static void Aim(Transform bone, Vector3 tip, Vector3 goal)
        {
            bone.rotation = Quaternion.FromToRotation(tip - bone.position, goal - bone.position) * bone.rotation;
        }
    }
}
