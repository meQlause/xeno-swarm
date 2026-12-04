using UnityEngine;

namespace ALS.Player
{
    public class PlayerVisuals : MonoBehaviour
    {
        [SerializeField]
        private PlayerFeelData _data;

        [SerializeField]
        private PlayerController _controller;

        [SerializeField]
        private DodgeController _dodge;

        [SerializeField]
        private Transform _armature;

        [SerializeField]
        private Transform _spine;

        private BodyPose _pose;
        private Vector3 _previousVelocity;
        private Vector3 _armaturePosition;
        private Quaternion _armatureRotation;
        private Vector3 _armatureScale;
        private Vector3 _spinePosition;

        public void Recoil()
        {
            _pose.Recoil();
        }

        public void Flinch(Vector3 worldDirection)
        {
            _pose.Flinch(transform.InverseTransformDirection(worldDirection));
        }

        public void OnPhase(DodgePhase phase)
        {
            _pose.OnPhase(phase);
        }

        private void Awake()
        {
            _pose = new BodyPose(_data);
            _pose.SnapYaw(transform.eulerAngles.y);
            _armaturePosition = _armature.localPosition;
            _armatureRotation = _armature.localRotation;
            _armatureScale = _armature.localScale;
            _spinePosition = _spine.localPosition;
        }

        private void LateUpdate()
        {
            var deltaTime = Time.deltaTime;
            if (deltaTime <= 0f)
            {
                return;
            }

            var velocity = _controller.Velocity;
            var acceleration = (velocity - _previousVelocity) / deltaTime;
            _previousVelocity = velocity;
            var travel = _dodge.IsAirborne ? _dodge.Direction : Vector3.zero;
            var input = new PoseInput(
                transform.InverseTransformDirection(acceleration),
                transform.InverseTransformDirection(travel),
                transform.eulerAngles.y
            );
            _pose.Step(deltaTime, input);
            ApplyArmature();
            ApplySpine();
        }

        private void ApplyArmature()
        {
            var lean = Quaternion.Euler(_pose.LeanEuler) * Quaternion.Euler(0f, _pose.YawOffset, 0f);
            _armature.SetLocalPositionAndRotation(
                _armaturePosition + (Vector3.up * _dodge.Height),
                lean * _armatureRotation
            );
            var axes = Quaternion.Inverse(_armatureRotation) * _pose.Scale;
            var local = new Vector3(Mathf.Abs(axes.x), Mathf.Abs(axes.y), Mathf.Abs(axes.z));
            _armature.localScale = Vector3.Scale(_armatureScale, local);
        }

        private void ApplySpine()
        {
            var parent = _spine.parent;
            var offset = parent.InverseTransformVector(transform.TransformVector(_pose.SpineOffset));
            _spine.localPosition = _spinePosition + offset;
            var bend = transform.rotation * Quaternion.Euler(_pose.SpineEuler) * Quaternion.Inverse(transform.rotation);
            _spine.rotation = bend * _spine.rotation;
        }
    }
}
