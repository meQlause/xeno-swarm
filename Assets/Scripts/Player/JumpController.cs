using System;
using ALS.Core;
using UnityEngine;
using UnityEngine.InputSystem;

namespace ALS.Player
{
    public class JumpController : MonoBehaviour, IMeleeReach
    {
        private const string JumpActionName = "Jump";

        [SerializeField]
        private JumpData _data;

        [SerializeField]
        private InputActionAsset _controls;

        [SerializeField]
        private PlayerController _player;

        [SerializeField]
        private DodgeController _roll;

        private InputAction _jumpInput;
        private DodgeStateMachine _machine;
        private DodgePhase _lastPhase;
        private float _lastRefill = 1f;
        private bool _hasThrustEnded;

        public event Action Launched;

        public event Action ThrustEnded;

        public event Action<Vector3> Landed;

        public event Action<DodgePhase> PhaseChanged;

        public event Action<float> RefillChanged;

        public event Action Refilled;

        public bool IsBusy => _machine.IsBusy;

        public float Height =>
            _machine.Phase == DodgePhase.Airborne
                ? JumpRules.Height(_machine.Progress, _data.PeakHeight, _data.RiseFraction)
                : 0f;

        public bool IsOutOfReach => JumpRules.IsOutOfReach(Height, _data.ReachHeight);

        public void Halt()
        {
            _lastPhase = DodgePhase.Ready;
            _machine.Reset();
            _player.Land();
            enabled = false;
        }

        private void Awake()
        {
            _jumpInput = _controls.FindAction(JumpActionName, true);
            _machine = new DodgeStateMachine(_data.ToTiming());
            _machine.PhaseChanged += OnPhaseChanged;
        }

        private void OnEnable()
        {
            _jumpInput.Enable();
        }

        private void OnDisable()
        {
            _jumpInput.Disable();
        }

        private void Update()
        {
            var deltaTime = Time.deltaTime;
            if (deltaTime <= 0f || !_player.enabled)
            {
                return;
            }

            if (_jumpInput.WasPressedThisFrame() && !_roll.IsBusy)
            {
                _machine.TryStart();
            }

            _machine.Tick(deltaTime);
            RaiseThrustEnd();
            RaiseRefill();
        }

        private void RaiseThrustEnd()
        {
            var isThrusting = _machine.Phase == DodgePhase.Airborne && _machine.Progress < _data.RiseFraction;
            var hasRisen = _machine.Phase == DodgePhase.Airborne && !isThrusting;
            if (hasRisen && !_hasThrustEnded)
            {
                ThrustEnded?.Invoke();
            }

            _hasThrustEnded = hasRisen;
        }

        private void RaiseRefill()
        {
            var refill = JumpRules.Refill(_machine.CooldownFill);
            if (!Mathf.Approximately(_lastRefill, refill))
            {
                _lastRefill = refill;
                RefillChanged?.Invoke(refill);
            }
        }

        private void OnPhaseChanged(DodgePhase phase)
        {
            PhaseChanged?.Invoke(phase);
            if (phase == DodgePhase.Airborne)
            {
                _player.Float();
                Launched?.Invoke();
            }
            else if (phase == DodgePhase.Landing)
            {
                _player.Land();
                Landed?.Invoke(transform.position);
            }
            else if (phase == DodgePhase.Ready && _lastPhase == DodgePhase.Cooldown)
            {
                Refilled?.Invoke();
            }

            _lastPhase = phase;
        }
    }
}
