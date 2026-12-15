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

        private LegAnimator _legs;
        private VelocityEstimator _velocity;

        private void Awake()
        {
            _legs = new LegAnimator(_animator, _player, _feel);
            _velocity = new VelocityEstimator(_avatar.VelocitySmoothing);
        }

        private void Update()
        {
            var deltaTime = Time.deltaTime;
            var velocity = _velocity.Step(transform.position, deltaTime);
            _legs.Apply(velocity, transform.eulerAngles.y, _player.MaxSpeed, deltaTime);
        }
    }
}
