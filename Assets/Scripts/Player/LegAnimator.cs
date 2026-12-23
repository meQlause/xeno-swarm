using UnityEngine;

namespace ALS.Player
{
    public class LegAnimator
    {
        private static readonly int _moveXId = Animator.StringToHash("MoveX");
        private static readonly int _moveZId = Animator.StringToHash("MoveZ");
        private static readonly int _legSpeedId = Animator.StringToHash("LegSpeed");

        private readonly Animator _animator;
        private readonly PlayerData _data;
        private readonly StrideSpeeds _strides;
        private readonly GlideGate _glide;

        public LegAnimator(Animator animator, PlayerData data, PlayerFeelData feel)
        {
            _animator = animator;
            _data = data;
            _strides = new StrideSpeeds(feel.LegClipSpeed, feel.BackClipSpeed, feel.SideClipSpeed);
            _glide = new GlideGate(feel.Glide);
        }

        public bool CanGlide { get; set; } = true;

        public bool IsGliding => _glide.IsGliding;

        public void Apply(Vector3 velocity, float yaw, float maxSpeed, float deltaTime)
        {
            var local = Quaternion.Euler(0f, -yaw, 0f) * velocity;
            if (CanGlide)
            {
                _glide.Step(local, deltaTime);
            }
            else
            {
                _glide.Ground();
            }

            var stepping = IsGliding ? Vector3.zero : velocity;
            var blend = LegBlend.Compute(stepping, yaw, maxSpeed, _data.IdleSpeed);
            _animator.SetFloat(_moveXId, blend.x, _data.BlendDamping, deltaTime);
            _animator.SetFloat(_moveZId, blend.y, _data.BlendDamping, deltaTime);
            var playback = LegBlend.PlaybackSpeed(stepping.magnitude, _strides.Along(local), _data.IdleSpeed);
            _animator.SetFloat(_legSpeedId, playback);
        }
    }
}
