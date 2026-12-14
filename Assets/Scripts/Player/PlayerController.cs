using ALS.Core;
using UnityEngine;
using UnityEngine.InputSystem;

namespace ALS.Player
{
    [RequireComponent(typeof(CharacterController))]
    public class PlayerController : MonoBehaviour, IAimSource
    {
        private const string MoveActionName = "Move";
        private const string AimActionName = "Aim";

        private static readonly int _moveXId = Animator.StringToHash("MoveX");
        private static readonly int _moveZId = Animator.StringToHash("MoveZ");
        private static readonly int _legSpeedId = Animator.StringToHash("LegSpeed");

        [SerializeField]
        private PlayerData _data;

        [SerializeField]
        private PlayerFeelData _feel;

        [SerializeField]
        private InputActionAsset _controls;

        [SerializeField]
        private Animator _animator;

        [SerializeField]
        private LayerMask _enemyMask;

        private CharacterController _body;
        private InputAction _moveInput;
        private InputAction _aimInput;
        private MoveRules _moveRules;
        private AimRules _aimRules;
        private AimAssist _aimAssist;
        private Knockback _knockback;
        private StatModifiers _stats;
        private EnemyPushOut _pushOut;
        private Collider[] _hits;
        private Vector3[] _targets;
        private Vector3 _velocity;
        private Vector3 _worldStick;
        private Vector3 _leapVelocity;
        private Vector3 _aimDirection;
        private bool _isLeaping;
        private float _yaw;

        public bool IsAiming => _aimDirection.sqrMagnitude > 0f;

        public Vector3 AimDirection => _aimDirection;

        public Transform Body => transform;

        public Vector3 Velocity => _velocity;

        public Vector3 WorldStick => _worldStick;

        public float EnvironmentSpeed { get; set; } = 1f;

        public bool IsLocked { get; set; }

        public void Face(Vector3 point)
        {
            var toward = point - transform.position;
            if (toward.x != 0f || toward.z != 0f)
            {
                _yaw = Mathf.Atan2(toward.x, toward.z) * Mathf.Rad2Deg;
            }
        }

        public void Leap(Vector3 velocity)
        {
            _leapVelocity = velocity;
            _isLeaping = true;
            Float();
        }

        public void Float() => _body.excludeLayers = _enemyMask;

        public void Land()
        {
            _isLeaping = false;
            _body.excludeLayers = 0;
            _pushOut.Apply(_data.LandingPushOut);
        }

        public void Knock(Vector3 direction)
        {
            if (!_stats.Stance.IsKnockbackImmune)
            {
                _knockback.Hit(direction);
            }
        }

        public void Bind(StatModifiers stats) => _stats = stats;

        public void Halt() => (_aimDirection, enabled) = (Vector3.zero, false);

        private void Awake()
        {
            _body = GetComponent<CharacterController>();
            _moveInput = _controls.FindAction(MoveActionName, true);
            _aimInput = _controls.FindAction(AimActionName, true);
            _moveRules = new MoveRules(_data.MaxSpeed, _data.Acceleration, _data.Deceleration, _data.MoveDeadZone);
            _aimRules = new AimRules(_data.AimThreshold, _data.TurnSpeed, _data.IdleSpeed);
            _aimAssist = new AimAssist(_data.AssistAngle, _data.AssistRange);
            _knockback = new Knockback(_feel.KnockbackDistance, _feel.KnockbackDecay);
            _pushOut = new EnemyPushOut(_body, _enemyMask, _data.AssistCandidates);
            _hits = new Collider[_data.AssistCandidates];
            _targets = new Vector3[_data.AssistCandidates];
            _yaw = transform.eulerAngles.y;
        }

        private void OnEnable()
        {
            _moveInput.Enable();
            _aimInput.Enable();
        }

        private void OnDisable()
        {
            _moveInput.Disable();
            _aimInput.Disable();
        }

        private void Update()
        {
            var deltaTime = Time.deltaTime;
            if (deltaTime <= 0f)
            {
                return;
            }

            Move(deltaTime);
            _aimDirection = ResolveAim(Read(_aimInput)).normalized;
            _yaw = _aimRules.Step(_yaw, _aimDirection, _velocity, deltaTime);
            transform.rotation = Quaternion.Euler(0f, _yaw, 0f);
            Animate(deltaTime);
        }

        private Vector2 Read(InputAction input) => IsLocked ? Vector2.zero : input.ReadValue<Vector2>();

        private void Move(float deltaTime)
        {
            _worldStick = MoveRules.ToWorld(Read(_moveInput), _data.ViewYaw);
            var scale = MoveRules.SpeedScale(_stats.MoveSpeedBonus, IsAiming, _feel.FiringSpeedScale);
            scale *= _stats.Stance.MoveScale * EnvironmentSpeed;
            _velocity = _isLeaping ? _leapVelocity : _moveRules.Step(_velocity, _worldStick, deltaTime, scale);
            var start = transform.position;
            var end = MoveRules.ClampToArena(start + (_velocity * deltaTime), _data.ArenaCenter, _data.ArenaRadius);
            _body.Move(end - start + (Physics.gravity * deltaTime));
            _velocity = Vector3.ProjectOnPlane(transform.position - start, Vector3.up) / deltaTime;
            ApplyKnockback(deltaTime);
        }

        private void ApplyKnockback(float deltaTime)
        {
            var origin = transform.position;
            var pushed = _knockback.Step(deltaTime) + origin;
            _body.Move(MoveRules.ClampToArena(pushed, _data.ArenaCenter, _data.ArenaRadius) - origin);
        }

        private Vector3 ResolveAim(Vector2 stick)
        {
            if (!_aimRules.IsAiming(stick))
            {
                return Vector3.zero;
            }

            var origin = transform.position;
            var count = Physics.OverlapSphereNonAlloc(origin, _data.AssistRange, _hits, _enemyMask);
            for (var index = 0; index < count; index++)
            {
                _targets[index] = _hits[index].transform.position;
            }

            return _aimAssist.Resolve(origin, MoveRules.ToWorld(stick, _data.ViewYaw), _targets, count);
        }

        private void Animate(float deltaTime)
        {
            var blend = LegBlend.Compute(
                _velocity,
                _yaw,
                _data.MaxSpeed * (1f + _stats.MoveSpeedBonus),
                _data.IdleSpeed
            );
            _animator.SetFloat(_moveXId, blend.x, _data.BlendDamping, deltaTime);
            _animator.SetFloat(_moveZId, blend.y, _data.BlendDamping, deltaTime);
            var playback = LegBlend.PlaybackSpeed(_velocity.magnitude, _feel.LegClipSpeed, _data.IdleSpeed);
            _animator.SetFloat(_legSpeedId, playback);
        }
    }
}
