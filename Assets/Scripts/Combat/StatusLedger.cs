using System;
using ALS.Core;

namespace ALS.Combat
{
    public class StatusLedger
    {
        private const float BurnDamagePerSecond = 5f;
        private const float BurnDuration = 4f;
        private const float BurnTickInterval = 0.5f;
        private const float ChillSlowPerStack = 0.7f;
        private const float ChillDuration = 3f;
        private const int FreezeStacks = 3;
        private const float FreezeDuration = 2.5f;
        private const float ShockStunDuration = 0.4f;
        private const float AcidVulnerability = 1.3f;
        private const float AcidDuration = 5f;
        private const int BaseChainTargets = 2;
        private const int WetChainTargets = 3;

        private float _burnRemaining;
        private float _burnTickTimer;
        private float _burnCarry;
        private int _chillStacks;
        private float _chillRemaining;
        private float _freezeRemaining;
        private float _shockRemaining;
        private float _acidRemaining;
        private float _wetRemaining;
        private float _oilRemaining;

        public bool IsBurning => _burnRemaining > 0f;

        public bool IsFrozen => _freezeRemaining > 0f;

        public bool IsStunned => _shockRemaining > 0f;

        public bool IsCorroded => _acidRemaining > 0f;

        public bool IsWet => _wetRemaining > 0f;

        public bool IsOiled => _oilRemaining > 0f;

        public int ChillStacks => _chillStacks;

        public int PendingChainTargets { get; private set; }

        public float DamageTakenMultiplier => IsCorroded ? AcidVulnerability : 1f;

        public float SpeedScale
        {
            get
            {
                if (IsFrozen || IsStunned)
                {
                    return 0f;
                }

                return _chillStacks switch
                {
                    1 => ChillSlowPerStack,
                    2 => ChillSlowPerStack * ChillSlowPerStack,
                    _ => 1f,
                };
            }
        }

        public void Reset()
        {
            _burnRemaining = _burnTickTimer = _burnCarry = 0f;
            _chillStacks = 0;
            _chillRemaining = _freezeRemaining = _shockRemaining = _acidRemaining = 0f;
            _wetRemaining = _oilRemaining = 0f;
            PendingChainTargets = 0;
        }

        public void SetWet(float seconds) => _wetRemaining = Math.Max(_wetRemaining, seconds);

        public void SetOiled(float seconds) => _oilRemaining = Math.Max(_oilRemaining, seconds);

        public int ConsumeChainTargets()
        {
            var targets = PendingChainTargets;
            PendingChainTargets = 0;
            return targets;
        }

        public void Apply(DamageKind kind, float intensity)
        {
            if (intensity <= 0f)
            {
                return;
            }

            switch (kind)
            {
                case DamageKind.Fire:
                    _burnTickTimer = _burnRemaining <= 0f ? BurnTickInterval : _burnTickTimer;
                    _burnRemaining = BurnDuration;
                    break;
                case DamageKind.Cryo:
                    ApplyCryo();
                    break;
                case DamageKind.Shock:
                    _shockRemaining = ShockStunDuration;
                    PendingChainTargets = IsWet ? WetChainTargets : BaseChainTargets;
                    break;
                case DamageKind.Acid:
                    _acidRemaining = AcidDuration;
                    break;
            }
        }

        public int Tick(float deltaTime)
        {
            if (deltaTime <= 0f)
            {
                return 0;
            }

            var burnDamage = TickBurn(deltaTime);
            TickCryo(deltaTime);
            _shockRemaining = Math.Max(0f, _shockRemaining - deltaTime);
            _acidRemaining = Math.Max(0f, _acidRemaining - deltaTime);
            _wetRemaining = Math.Max(0f, _wetRemaining - deltaTime);
            _oilRemaining = Math.Max(0f, _oilRemaining - deltaTime);
            return burnDamage;
        }

        private void ApplyCryo()
        {
            if (IsFrozen)
            {
                _freezeRemaining = FreezeDuration;
                return;
            }

            _chillStacks++;
            if (_chillStacks >= FreezeStacks)
            {
                _chillStacks = 0;
                _chillRemaining = 0f;
                _freezeRemaining = FreezeDuration;
                return;
            }

            _chillRemaining = ChillDuration;
        }

        private int TickBurn(float deltaTime)
        {
            if (_burnRemaining <= 0f)
            {
                return 0;
            }

            var activeTime = Math.Min(deltaTime, _burnRemaining);
            _burnRemaining -= activeTime;
            _burnTickTimer -= activeTime;
            var total = 0;
            while (_burnTickTimer <= 0f)
            {
                _burnTickTimer += BurnTickInterval;
                _burnCarry += BurnDamagePerSecond * BurnTickInterval;
                var whole = (int)_burnCarry;
                _burnCarry -= whole;
                total += whole;
            }

            if (_burnRemaining <= 0f)
            {
                _burnCarry = 0f;
            }

            return total;
        }

        private void TickCryo(float deltaTime)
        {
            if (_freezeRemaining > 0f)
            {
                _freezeRemaining = Math.Max(0f, _freezeRemaining - deltaTime);
                return;
            }

            _chillRemaining = Math.Max(0f, _chillRemaining - deltaTime);
            if (_chillRemaining <= 0f)
            {
                _chillStacks = 0;
            }
        }
    }
}
