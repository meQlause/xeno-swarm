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
        private readonly PlayerFeelData _feel;

        public LegAnimator(Animator animator, PlayerData data, PlayerFeelData feel)
        {
            _animator = animator;
            _data = data;
            _feel = feel;
        }

        public void Apply(Vector3 velocity, float yaw, float maxSpeed, float deltaTime)
        {
            var blend = LegBlend.Compute(velocity, yaw, maxSpeed, _data.IdleSpeed);
            _animator.SetFloat(_moveXId, blend.x, _data.BlendDamping, deltaTime);
            _animator.SetFloat(_moveZId, blend.y, _data.BlendDamping, deltaTime);
            var playback = LegBlend.PlaybackSpeed(velocity.magnitude, _feel.LegClipSpeed, _data.IdleSpeed);
            _animator.SetFloat(_legSpeedId, playback);
        }
    }
}
