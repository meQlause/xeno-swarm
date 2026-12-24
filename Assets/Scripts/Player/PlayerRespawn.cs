using ALS.Combat;
using UnityEngine;

namespace ALS.Player
{
    [RequireComponent(typeof(CharacterController))]
    public class PlayerRespawn : MonoBehaviour
    {
        private static readonly int _deathId = Animator.StringToHash("Death");

        [SerializeField]
        private PlayerController _controller;

        [SerializeField]
        private DodgeController _dodge;

        [SerializeField]
        private JumpController _jump;

        [SerializeField]
        private HealthComponent _health;

        [SerializeField]
        private Animator _animator;

        [SerializeField]
        [Min(0f)]
        private float _graceSeconds = 1.5f;

        private CharacterController _body;

        public void Refill()
        {
            _health.ResetHealth(_health.Health.Max);
        }

        public void Face(Vector3 point) => _controller.Face(point);

        public void Respawn(Vector3 position)
        {
            _body.enabled = false;
            transform.position = position;
            _body.enabled = true;
            _animator.ResetTrigger(_deathId);
            _animator.Rebind();
            _controller.enabled = true;
            _dodge.enabled = true;
            _jump.enabled = true;
            Refill();
            _health.GrantInvulnerability(_graceSeconds);
        }

        private void Awake()
        {
            _body = GetComponent<CharacterController>();
        }
    }
}
