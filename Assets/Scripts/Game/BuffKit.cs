using System;
using ALS.Combat;
using ALS.Core;

namespace ALS.Game
{
    public class BuffKit
    {
        private static readonly BuffKind[] _kinds = (BuffKind[])Enum.GetValues(typeof(BuffKind));
        private readonly BuffLedger _ledger = new BuffLedger();
        private readonly StatModifiers _stats;
        private readonly Health _health;
        private readonly LootTuning _tuning;

        public BuffKit(StatModifiers stats, Health health, LootTuning tuning)
        {
            _stats = stats;
            _health = health;
            _tuning = tuning;
            _ledger.Changed += OnChanged;
        }

        public event Action<BuffKind, float> Ticked;

        public bool TryCollect(ItemKind item)
        {
            if (!BuffLedger.TryFrom(item, out var buff))
            {
                return false;
            }

            _ledger.Activate(buff, _tuning.Seconds(buff));
            Refresh(buff, true);
            return true;
        }

        public void Tick(float deltaTime)
        {
            _ledger.Tick(deltaTime);
            foreach (var kind in _kinds)
            {
                if (_ledger.IsActive(kind))
                {
                    Ticked?.Invoke(kind, _ledger.Remaining(kind));
                }
            }
        }

        private void OnChanged(BuffKind kind, bool isOn)
        {
            Refresh(kind, isOn);
            Ticked?.Invoke(kind, _ledger.Remaining(kind));
        }

        private void Refresh(BuffKind kind, bool isOn)
        {
            switch (kind)
            {
                case BuffKind.Overdrive:
                    _stats.BuffFireRate = isOn ? _tuning.OverdriveFireRate : 0f;
                    break;
                case BuffKind.Piercing:
                    _stats.BuffPierce = isOn ? _tuning.PiercingBonus : 0;
                    break;
                default:
                    _health.SetShield(isOn ? HealRules.Amount(_health.Max, _tuning.ShieldFraction) : 0);
                    break;
            }
        }
    }
}
