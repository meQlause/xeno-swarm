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
        private JumpController _jump;

        [SerializeField]
        private Transform _armature;

        [SerializeField]
        private Transform _spine;

        [SerializeField]
        private Transform _gunArm;

        private SkinnedMeshRenderer[] _bodies;
        private BodyPose _pose;
        private VentPose _vent;
        private ReloadPose _reload;
        private MeleePose _melee;
        private Vector3 _previousVelocity;
        private Vector3 _armaturePosition;
        private Quaternion _armatureRotation;
        private Vector3 _armatureScale;
        private Vector3 _spinePosition;

        public SkinnedMeshRenderer[] Bodies => _bodies;

        public void Recoil()
        {
            _pose.Recoil();
        }

        public void Flinch(Vector3 worldDirection)
        {
            _pose.Flinch(transform.InverseTransformDirection(worldDirection));
        }

        public void BeginVent()
        {
            _vent.Begin();
        }

        public void EndVent()
        {
            _vent.End();
        }

        public void BeginReload(float durationSeconds)
        {
            _reload.Begin(durationSeconds);
        }

        public void CancelReload()
        {
            _reload.Cancel();
        }

        public void PlayMelee()
        {
            _melee.Play();
        }

        public void OnPlant(bool isPlanted)
        {
            _pose.OnPlant(isPlanted);
        }

        public void OnPhase(DodgePhase phase)
        {
            _pose.OnPhase(phase);
        }

        private void Awake()
        {
            var bodyRoot = _controller != null ? _controller.transform : transform;
            _bodies = bodyRoot.GetComponentsInChildren<SkinnedMeshRenderer>();
            _pose = new BodyPose(_data);
            _vent = new VentPose(_data);
            _reload = new ReloadPose(_data);
            _melee = new MeleePose();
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
            var input = new PoseInput(transform.InverseTransformDirection(acceleration), transform.eulerAngles.y);
            _pose.Step(deltaTime, input);
            _vent.Step(deltaTime);
            _reload.Step(deltaTime);
            _melee.Step(deltaTime);
            ApplyArmature();
            ApplySpine();
            ApplyGunArm();
        }

        private void ApplyArmature()
        {
            var lean = Quaternion.Euler(_pose.LeanEuler) * Quaternion.Euler(0f, _pose.YawOffset, 0f);
            _armature.SetLocalPositionAndRotation(
                _armaturePosition + (Vector3.up * _jump.Height),
                lean * _armatureRotation
            );
            var tucked = _pose.Scale;
            tucked.y *= _dodge.Tuck;
            var axes = Quaternion.Inverse(_armatureRotation) * tucked;
            var local = new Vector3(Mathf.Abs(axes.x), Mathf.Abs(axes.y), Mathf.Abs(axes.z));
            _armature.localScale = Vector3.Scale(_armatureScale, local);
            ApplyRoll();
        }

        private void ApplyRoll()
        {
            if (_dodge.RollDegrees <= 0f)
            {
                return;
            }

            var pivot = transform.position + _dodge.PivotOffset;
            _armature.RotateAround(pivot, Vector3.Cross(Vector3.up, _dodge.Direction), _dodge.RollDegrees);
        }

        private void ApplySpine()
        {
            var parent = _spine.parent;
            var offset = parent.InverseTransformVector(transform.TransformVector(_pose.SpineOffset));
            _spine.localPosition = _spinePosition + offset;
            var bend =
                transform.rotation
                * Quaternion.Euler(_pose.SpineEuler + _melee.SpineEuler)
                * Quaternion.Inverse(transform.rotation);
            _spine.rotation = bend * _spine.rotation;
        }

        private void ApplyGunArm()
        {
            var euler = _vent.ArmEuler + _reload.ArmEuler + _melee.ArmEuler;
            var bend = transform.rotation * Quaternion.Euler(euler) * Quaternion.Inverse(transform.rotation);
            _gunArm.rotation = bend * _gunArm.rotation;
        }
    }
}
