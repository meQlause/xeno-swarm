using ALS.Core;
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
        private Transform _offArm;
        private BodyPose _pose;
        private VentPose _vent;
        private WeaponHoldPose _hold;
        private ReloadPose _reload;
        private MeleePose _melee;
        private GlideRig _glide;
        private RunRig _run;
        private Vector3 _previousVelocity;
        private Vector3 _armaturePosition;
        private Quaternion _armatureRotation;
        private Vector3 _armatureScale;
        private Vector3 _spinePosition;

        public SkinnedMeshRenderer[] Bodies => _bodies;

        public Transform Armature => _armature;

        public void Recoil() => _pose.Recoil();

        public void Flinch(Vector3 worldDirection) => _pose.Flinch(transform.InverseTransformDirection(worldDirection));

        public void BeginVent() => _vent.Begin();

        public void EndVent() => _vent.End();

        public void SetHoldStyle(WeaponHoldStyle style)
        {
            _hold.SetStyle(style);
            _run.Style = style;
        }

        public void HoldMuzzle(Transform muzzle) => _run.HoldMuzzle(muzzle);

        public void BeginReload(float durationSeconds) => _reload.Begin(durationSeconds);

        public void BeginReload(float durationSeconds, WeaponReloadStyle style) =>
            _reload.Begin(durationSeconds, style);

        public void CancelReload() => _reload.Cancel();

        public void PlayMelee() => _melee.Play();

        public void OnPlant(bool isPlanted) => _pose.OnPlant(isPlanted);

        public void OnPhase(DodgePhase phase) => _pose.OnPhase(phase);

        private void Awake()
        {
            var bodyRoot = _controller != null ? _controller.transform : transform;
            _bodies = bodyRoot.GetComponentsInChildren<SkinnedMeshRenderer>();
            _offArm = BoneFinder.Mirror(_gunArm, _armature);
            _pose = new BodyPose(_data);
            _vent = new VentPose(_data);
            _hold = new WeaponHoldPose();
            _reload = new ReloadPose(_data);
            _melee = new MeleePose();
            _glide = new GlideRig(transform, _armature, _data.Glide);
            _run = new RunRig(transform, _armature, _data.Run);
            _pose.SnapYaw(transform.eulerAngles.y);
            _armaturePosition = _armature.localPosition;
            _armatureRotation = _armature.localRotation;
            _armatureScale = _armature.localScale;
            _spinePosition = _spine.localPosition;
        }

        private void Start() => _glide.LightJets();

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
            _hold.Step(deltaTime);
            _reload.Step(deltaTime);
            _melee.Step(deltaTime);
            StepMotion(deltaTime, transform.InverseTransformDirection(velocity));
            ApplyArmature();
            ApplySpine();
            ApplyArms();
            var facing = transform.rotation * Quaternion.Euler(0f, _pose.YawOffset, 0f);
            _glide.ApplyLegs(facing);
            _run.Apply(facing);
        }

        private void StepMotion(float deltaTime, Vector3 localVelocity)
        {
            var isGliding = _controller.IsGliding;
            _glide.Pose.Step(deltaTime, isGliding, localVelocity);
            _glide.Burn(isGliding && !_jump.IsBusy);
            var isBusy = !_controller.enabled || _vent.IsVenting || _reload.IsReloading || _melee.IsPlaying;
            var isGrounded = !_jump.IsBusy && !_dodge.IsBusy;
            var stepping = _controller.enabled && !isGliding ? localVelocity : Vector3.zero;
            _run.Step(new RunState(stepping, _controller.IsAiming, isBusy, isGrounded), transform.forward, deltaTime);
        }

        private void ApplyArmature()
        {
            var lean = Quaternion.Euler(_pose.LeanEuler) * Quaternion.Euler(0f, _pose.YawOffset, 0f);
            _armature.SetLocalPositionAndRotation(
                _armaturePosition + (Vector3.up * _jump.Height) + _glide.Pose.Offset + _run.Pose.Offset,
                _glide.Pose.Lean * lean * _armatureRotation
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
            var euler = _pose.SpineEuler + _hold.SpineEuler + _reload.SpineEuler + _melee.SpineEuler;
            var bend =
                transform.rotation
                * Quaternion.Euler(euler + _glide.Pose.SpineEuler)
                * Quaternion.Inverse(transform.rotation);
            _spine.rotation = bend * _spine.rotation;
        }

        private void ApplyArms()
        {
            var gunEuler = _hold.GunArmEuler + _vent.ArmEuler + _reload.ArmEuler + _melee.ArmEuler;
            ApplyBoneBend(_gunArm, gunEuler);
            if (_offArm != null)
            {
                ApplyBoneBend(_offArm, _hold.OffArmEuler + _reload.OffArmEuler);
            }
        }

        private void ApplyBoneBend(Transform bone, Vector3 euler)
        {
            var bend = transform.rotation * Quaternion.Euler(euler) * Quaternion.Inverse(transform.rotation);
            bone.rotation = bend * bone.rotation;
        }
    }
}
