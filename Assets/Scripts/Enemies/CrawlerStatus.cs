using System;
using ALS.Combat;
using ALS.Core;
using UnityEngine;

namespace ALS.Enemies
{
    public class CrawlerStatus
    {
        private readonly StatusLedger _ledger = new StatusLedger();
        private float _slowScale = 1f;
        private float _slowRemaining;
        private float _lureRemaining;

        public float SpeedScale => (_slowRemaining > 0f ? _slowScale : 1f) * _ledger.SpeedScale;

        public bool IsStunned => (_slowRemaining > 0f && _slowScale <= 0f) || _ledger.IsStunned;

        public bool IsFrozen => _ledger.IsFrozen;

        public bool IsStopped => IsStunned || IsFrozen;

        public bool IsWet => _ledger.IsWet;

        public bool IsOiled => _ledger.IsOiled;

        public float DamageTakenMultiplier => _ledger.DamageTakenMultiplier;

        public DamageKind LastDamageKind { get; private set; }

        public bool IsHeavyBlast { get; private set; }

        public bool HasLure => _lureRemaining > 0f;

        public Vector3 LurePoint { get; private set; }

        public void Reset()
        {
            _slowScale = 1f;
            _slowRemaining = 0f;
            _lureRemaining = 0f;
            LastDamageKind = DamageKind.Plasma;
            IsHeavyBlast = false;
            _ledger.Reset();
        }

        public void RecordHit(DamageInfo info, int heavyThreshold)
        {
            LastDamageKind = info.Kind;
            IsHeavyBlast = info.Amount >= heavyThreshold;
            if (ElementCombos.ShouldSpreadFire(_ledger.IsOiled, info.Kind))
            {
                _ledger.Apply(DamageKind.Fire, 1f);
            }
        }

        public void Apply(StaggerImpulse impulse)
        {
            _slowScale = _slowRemaining > 0f ? Math.Min(_slowScale, impulse.SlowScale) : impulse.SlowScale;
            _slowRemaining = Math.Max(_slowRemaining, impulse.SlowSeconds);
        }

        public void ApplyElement(DamageKind kind, float intensity)
        {
            LastDamageKind = kind;
            _ledger.Apply(kind, intensity);
        }

        public void Lure(Vector3 point, float seconds)
        {
            LurePoint = point;
            _lureRemaining = seconds;
        }

        public int Tick(float deltaTime, Health health, Vector3 position)
        {
            var burnDamage = Tick(deltaTime);
            health.SetVulnerability(DamageTakenMultiplier);
            if (burnDamage > 0)
            {
                health.Damage(new DamageInfo(burnDamage, false, position, Vector3.zero).WithKind(DamageKind.Fire));
            }

            return burnDamage;
        }

        public int Tick(float deltaTime)
        {
            _slowRemaining = Math.Max(0f, _slowRemaining - deltaTime);
            _lureRemaining = Math.Max(0f, _lureRemaining - deltaTime);
            return _ledger.Tick(deltaTime);
        }
    }
}
