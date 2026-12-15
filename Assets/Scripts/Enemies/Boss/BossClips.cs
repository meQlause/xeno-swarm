using UnityEngine;

namespace ALS.Enemies
{
    internal sealed class BossClips
    {
        private static readonly int[] _clipIds =
        {
            Animator.StringToHash("Walk"),
            Animator.StringToHash("Roar"),
            Animator.StringToHash("Stomp"),
            Animator.StringToHash("Spit"),
            Animator.StringToHash("Spawn"),
        };

        private Animator _animator;
        private BossAttack _last;

        internal BossClips(Animator animator)
        {
            _animator = animator;
        }

        internal void SetAnimator(Animator animator) => _animator = animator;

        internal void Restart(BossAttack attack)
        {
            _last = attack;
            _animator.Play(_clipIds[(int)attack], 0, 0f);
        }

        internal void Follow(BossAttack attack)
        {
            if (attack != _last)
            {
                Restart(attack);
            }
        }
    }
}
