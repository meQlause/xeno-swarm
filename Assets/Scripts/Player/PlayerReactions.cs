using ALS.Combat;
using UnityEngine;

namespace ALS.Player
{
    public class PlayerReactions : MonoBehaviour
    {
        private static readonly int _hitId = Animator.StringToHash("Hit");
        private static readonly int _deathId = Animator.StringToHash("Death");

        [SerializeField]
        private HealthComponent _healthComponent;

        [SerializeField]
        private Animator _animator;

        [SerializeField]
        private PlayerController _controller;

        [SerializeField]
        private DodgeController _dodge;

        [SerializeField]
        private JumpController _jump;

        [SerializeField]
        private PlayerVisuals _visuals;

        private void Start()
        {
            _healthComponent.Health.Damaged += OnDamaged;
            _healthComponent.Health.Died += OnDied;
        }

        private void OnDamaged(DamageInfo info)
        {
            _animator.SetTrigger(_hitId);
            _visuals.Flinch(info.Direction);
            _controller.Knock(info.Direction);
        }

        private void OnDied()
        {
            _animator.ResetTrigger(_hitId);
            _animator.SetTrigger(_deathId);
            _controller.Halt();
            _dodge.Halt();
            _jump.Halt();
        }
    }
}
