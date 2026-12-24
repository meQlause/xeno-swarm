using System;
using ALS.Combat;
using ALS.Core;
using UnityEngine;
using UnityEngine.InputSystem;

namespace ALS.Player
{
    public class DodgeController : MonoBehaviour
    {
        private const string RollActionName = "Roll";

        [SerializeField]
        private DodgeData _data;

        [SerializeField]
        private InputActionAsset _controls;

        [SerializeField]
        private PlayerController _player;

        [SerializeField]
        private HealthComponent _health;

        [SerializeField]
        private JumpController _jump;

        private InputAction _rollInput;
        private DodgeStateMachine _machine;
        private PlantHold _plant;
        private bool _wasPlanted;
        private Vector3 _direction;
        private StatModifiers _stats;
        private AbilityCharge _lastCharge;

        public event Action Launched;

        public event Action<Vector3> Landed;

        public event Action<DodgePhase> PhaseChanged;

        public event Action<AbilityCharge> ChargeChanged;

        public event Action<bool> PlantChanged;

        public bool IsBusy => _machine.IsBusy;

        public bool IsAirborne => _machine.Phase == DodgePhase.Airborne;

        public bool IsPlanted => _plant.IsPlanted;

        public bool IsChained => _machine.IsChained;

        public float RollSeconds => _machine.RollSeconds;

        public Vector3 Direction => _direction;

        public float RollDegrees => IsAirborne ? DodgeRules.RollAngle(_machine.Progress) : 0f;

        public float Tuck => IsAirborne ? DodgeRules.TuckScale(_machine.Progress, _data.TuckScale, _data.TuckEdge) : 1f;

        public Vector3 PivotOffset => Vector3.up * _data.RollPivotHeight;

        public void Bind(StatModifiers stats)
        {
            _stats = stats;
        }

        public void Halt()
        {
            _machine.Reset();
            _plant.Tick(0f, false, false);
            RaisePlant();
            _player.Land();
            enabled = false;
        }

        private void Awake()
        {
            _rollInput = _controls.FindAction(RollActionName, true);
            _machine = new DodgeStateMachine(_data.ToTiming());
            _machine.PhaseChanged += OnPhaseChanged;
            _plant = new PlantHold(_data.PlantHoldSeconds);
        }

        private void OnEnable()
        {
            _rollInput.Enable();
        }

        private void OnDisable()
        {
            _rollInput.Disable();
        }

        private void Update()
        {
            var deltaTime = Time.deltaTime;
            if (deltaTime <= 0f || !_player.enabled)
            {
                return;
            }

            if (_rollInput.WasPressedThisFrame() && !_jump.IsBusy && _machine.TryStart())
            {
                _direction = DodgeRules.ResolveDirection(_player.WorldStick, transform.forward, _data.StickThreshold);
            }

            _machine.SetCooldownReduction(_stats.RollCooldownReduction);
            _machine.SetCharges(_stats.IsActive(UpgradeEffect.FlickerRoll) ? _data.FlickerCharges : 1);
            _machine.Tick(deltaTime);
            RaiseCharge();
            var canPlant = _stats.IsActive(UpgradeEffect.Siege) && !IsBusy && !_jump.IsBusy;
            _plant.Tick(deltaTime, _rollInput.IsPressed(), canPlant);
            RaisePlant();
        }

        private void RaisePlant()
        {
            if (_plant.IsPlanted != _wasPlanted)
            {
                _wasPlanted = _plant.IsPlanted;
                PlantChanged?.Invoke(_wasPlanted);
            }
        }

        private void RaiseCharge()
        {
            var charge = _machine.Charge;
            if (!charge.IsSameAs(_lastCharge))
            {
                _lastCharge = charge;
                ChargeChanged?.Invoke(charge);
            }
        }

        private void OnPhaseChanged(DodgePhase phase)
        {
            PhaseChanged?.Invoke(phase);
            if (phase == DodgePhase.Airborne)
            {
                _player.Leap(_direction * (_data.Distance / _data.AirSeconds));
                _health.GrantInvulnerability(_data.AirSeconds);
                Launched?.Invoke();
            }
            else if (phase == DodgePhase.Landing)
            {
                _player.Land();
                Landed?.Invoke(transform.position);
            }
        }
    }
}
