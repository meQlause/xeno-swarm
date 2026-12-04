using UnityEngine;

namespace ALS.Enemies
{
    public class ArmatureRig
    {
        private readonly Transform _armature;
        private readonly Vector3 _position;
        private readonly Quaternion _rotation;
        private readonly Vector3 _scale;

        public ArmatureRig(Transform armature)
        {
            _armature = armature;
            _position = armature.localPosition;
            _rotation = armature.localRotation;
            _scale = armature.localScale;
        }

        public void Apply(Vector3 offset, Vector3 euler, float scale)
        {
            _armature.SetLocalPositionAndRotation(_position + offset, Quaternion.Euler(euler) * _rotation);
            _armature.localScale = _scale * scale;
        }
    }
}
