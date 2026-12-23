using ALS.Core;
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
            Animator.StringToHash("Sweep"),
            Animator.StringToHash("Slam"),
            Animator.StringToHash("Dive"),
            Animator.StringToHash("Surge"),
            Animator.StringToHash("Emerge"),
            Animator.StringToHash("Pulse"),
            Animator.StringToHash("Lash"),
            Animator.StringToHash("Grab"),
            Animator.StringToHash("Blink"),
            Animator.StringToHash("Exposed"),
            Animator.StringToHash("Break"),
        };

        private Animator _animator;
        private BossAttack _last;
        private float _pace = 1f;

        internal BossClips(Animator animator)
        {
            _animator = animator;
        }

        internal void SetAnimator(Animator animator) => _animator = animator;

        internal void Pace(BossCue cue, StrikeLook look)
        {
            if (cue.Kind == BossCueKind.Expose)
            {
                return;
            }

            _pace = cue.Kind == BossCueKind.Telegraph && look != null ? look.ClipRate(cue.Seconds) : 1f;
            if (cue.Kind != BossCueKind.Telegraph)
            {
                _animator.speed = _pace;
            }
        }

        internal void Restart(BossAttack attack)
        {
            _last = attack;
            _animator.speed = _pace;
            var stateId = _clipIds[(int)attack];
            _animator.Play(_animator.HasState(0, stateId) ? stateId : _clipIds[0], 0, 0f);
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
