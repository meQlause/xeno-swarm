using System;
using UnityEngine;

namespace ALS.Player
{
    public class DodgeStateMachine
    {
        private const float MinimumCooldown = 0.1f;

        private readonly DodgeTiming _timing;
        private float _elapsed;
        private float _cooldownReduction;

        public DodgeStateMachine(DodgeTiming timing)
        {
            _timing = timing;
        }

        public event Action<DodgePhase> PhaseChanged;

        public DodgePhase Phase { get; private set; }

        public bool IsBusy => Phase != DodgePhase.Ready && Phase != DodgePhase.Cooldown;

        public float Progress => Phase == DodgePhase.Airborne ? Mathf.Clamp01(_elapsed / _timing.Airborne) : 0f;

        public float CooldownFill
        {
            get
            {
                return Phase switch
                {
                    DodgePhase.Ready => 0f,
                    DodgePhase.Cooldown => 1f - Mathf.Clamp01(_elapsed / CooldownSeconds),
                    _ => 1f,
                };
            }
        }

        private float CooldownSeconds => Mathf.Max(MinimumCooldown, _timing.Cooldown - _cooldownReduction);

        public void SetCooldownReduction(float seconds)
        {
            _cooldownReduction = Mathf.Max(0f, seconds);
        }

        public bool TryStart()
        {
            if (Phase != DodgePhase.Ready)
            {
                return false;
            }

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
            PhaseChanged?.Invoke(phase);
        }
    }
}
