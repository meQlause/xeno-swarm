using System;
using ALS.Core;
using UnityEngine;

namespace ALS.Player
{
    public class DodgeStateMachine
    {
        private const float MinimumCooldown = 0.1f;

        private readonly DodgeTiming _timing;
        private float _elapsed;
        private float _cooldownReduction;
        private int _charges = 1;
        private int _used;

        public DodgeStateMachine(DodgeTiming timing)
        {
            _timing = timing;
        }

        public event Action<DodgePhase> PhaseChanged;

        public DodgePhase Phase { get; private set; }

        public bool IsBusy => Phase != DodgePhase.Ready && Phase != DodgePhase.Cooldown;

        public float Progress => Phase == DodgePhase.Airborne ? Mathf.Clamp01(_elapsed / _timing.Airborne) : 0f;

        public AbilityCharge Charge
        {
            get
            {
                var total = _timing.Anticipation + _timing.Airborne + _timing.Landing + CooldownSeconds;
                if (Phase == DodgePhase.Ready)
                {
                    return new AbilityCharge(0f, total, _charges);
                }

                var usesLeft = Phase == DodgePhase.Cooldown ? Math.Max(0, _charges - _used) : 0;
                return new AbilityCharge(SecondsUntilReady(), total, usesLeft);
            }
        }

        public bool IsChained => _used > 1;

        public float RollSeconds
        {
            get
            {
                return Phase switch
                {
                    DodgePhase.Anticipation => _elapsed,
                    DodgePhase.Airborne => _timing.Anticipation + _elapsed,
                    _ => float.MaxValue,
                };
            }
        }

        private float CooldownSeconds => Mathf.Max(MinimumCooldown, _timing.Cooldown - _cooldownReduction);

        public void SetCooldownReduction(float seconds)
        {
            _cooldownReduction = Mathf.Max(0f, seconds);
        }

        public void SetCharges(int charges)
        {
            _charges = Math.Max(1, charges);
        }

        public bool TryStart()
        {
            var isChain = Phase == DodgePhase.Cooldown && _used < _charges;
            if (Phase != DodgePhase.Ready && !isChain)
            {
                return false;
            }

            _used = Phase == DodgePhase.Ready ? 1 : _used + 1;
            _elapsed = 0f;
            Enter(DodgePhase.Anticipation);
            return true;
        }

        public void Reset()
        {
            _elapsed = 0f;
            Enter(DodgePhase.Ready);
        }

        public void Tick(float deltaTime)
        {
            if (Phase == DodgePhase.Ready)
            {
                return;
            }

            _elapsed += deltaTime;
            while (Phase != DodgePhase.Ready && _elapsed >= DurationOf(Phase))
            {
                _elapsed -= DurationOf(Phase);
                Enter(Phase == DodgePhase.Cooldown ? DodgePhase.Ready : Phase + 1);
            }
        }

        private float SecondsUntilReady()
        {
            var seconds = -_elapsed;
            for (var phase = Phase; phase != DodgePhase.Cooldown; phase++)
            {
                seconds += DurationOf(phase);
            }

            return seconds + CooldownSeconds;
        }

        private float DurationOf(DodgePhase phase)
        {
            return phase switch
            {
                DodgePhase.Anticipation => _timing.Anticipation,
                DodgePhase.Airborne => _timing.Airborne,
                DodgePhase.Landing => _timing.Landing,
                _ => CooldownSeconds,
            };
        }

        private void Enter(DodgePhase phase)
        {
            Phase = phase;
            _used = phase == DodgePhase.Ready ? 0 : _used;
            PhaseChanged?.Invoke(phase);
        }
    }
}
