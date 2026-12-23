using ALS.Player;
using UnityEngine;

namespace ALS.Net
{
    public class NetAvatarPuppet : MonoBehaviour
    {
        [SerializeField]
        private Animator _animator;

        [SerializeField]
        private PlayerData _player;

        [SerializeField]
        private PlayerFeelData _feel;

        [SerializeField]
        private NetAvatarData _avatar;

        [SerializeField]
        private Transform _armature;

        [SerializeField]
        private Transform _spine;

        private LegAnimator _legs;
        private VelocityEstimator _velocity;
        private GlideRig _glide;
        private Vector3 _localVelocity;
        private Vector3 _armaturePosition;
        private Quaternion _armatureRotation;

        private void Awake()
        {
            _legs = new LegAnimator(_animator, _player, _feel);
            _velocity = new VelocityEstimator(_avatar.VelocitySmoothing);
            _glide = new GlideRig(transform, _armature, _feel.Glide);
            _armaturePosition = _armature.localPosition;
            _armatureRotation = _armature.localRotation;
        }

        private void Start() => _glide.LightJets();

        private void Update()
        {
            var deltaTime = Time.deltaTime;
            var velocity = _velocity.Step(transform.position, deltaTime);
            _legs.Apply(velocity, transform.eulerAngles.y, _player.MaxSpeed, deltaTime);
            _localVelocity = transform.InverseTransformDirection(velocity);
        }

        private void LateUpdate()
        {
            var pose = _glide.Pose;
            pose.Step(Time.deltaTime, _legs.IsGliding, _localVelocity);
            _glide.Burn(_legs.IsGliding);
            _armature.SetLocalPositionAndRotation(_armaturePosition + pose.Offset, pose.Lean * _armatureRotation);
            var facing = transform.rotation;
            _spine.rotation = facing * Quaternion.Euler(pose.SpineEuler) * Quaternion.Inverse(facing) * _spine.rotation;
            _glide.ApplyLegs(facing);
        }
    }
}
