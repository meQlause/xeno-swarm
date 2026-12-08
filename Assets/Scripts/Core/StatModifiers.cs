using System;

namespace ALS.Core
{
    public class StatModifiers
    {
        private const int MaxSignatures = 16;

        private readonly float[] _totals = new float[Enum.GetValues(typeof(UpgradeEffect)).Length];
        private readonly bool[] _signatures = new bool[MaxSignatures];

        public StanceBuffs Stance { get; } = new StanceBuffs();

        public float BuffFireRate { get; set; }

        public int BuffPierce { get; set; }

        public float DamageBonus => ((1f + Total(UpgradeEffect.Damage)) * Stance.DamageMultiplier) - 1f;

        public float FireRateBonus => Total(UpgradeEffect.FireRate) + Stance.FireRateBonus + BuffFireRate;

        public float MoveSpeedBonus => Total(UpgradeEffect.MoveSpeed);

        public float PickupRadiusBonus => Total(UpgradeEffect.PickupRadius);

        public float CritChanceBonus => Total(UpgradeEffect.CritChance);

        public float RegenPerSecond => Total(UpgradeEffect.Regen);

        public int Pierce => (int)Total(UpgradeEffect.Pierce) + BuffPierce;

        public int ExtraBolts => (int)Total(UpgradeEffect.ExtraBolt);

        public float CritMultiplierBonus => Total(UpgradeEffect.CritMultiplier);

        public float Armor => Total(UpgradeEffect.Armor);

        public float RollCooldownReduction => Total(UpgradeEffect.RollCooldown);

        public float HeatReduction => Total(UpgradeEffect.HeatReduction) + Stance.HeatReduction;

        public float MaxHealthBonus => Total(UpgradeEffect.MaxHealth);

        public float MaxHealthPercent => Total(UpgradeEffect.MaxHealthPercent);

        public float ScrapGainBonus => Total(UpgradeEffect.ScrapGain);

        public float AmmoCapacityBonus => Total(UpgradeEffect.AmmoCapacity);

        public bool HasExplosion => Total(UpgradeEffect.Explosive) > 0f || Stance.IsExplosive;

        public void Apply(UpgradeEffect effect, float amount)
        {
            _totals[(int)effect] += amount;
        }

        public void UnlockSignature(int modId)
        {
            if (modId > 0 && modId < _signatures.Length)
            {
                _signatures[modId] = true;
            }
        }

        public bool HasSignature(int modId)
        {
            return modId > 0 && modId < _signatures.Length && _signatures[modId];
        }

        public void Reset()
        {
            Array.Clear(_totals, 0, _totals.Length);
            Array.Clear(_signatures, 0, _signatures.Length);
        }

        public bool IsActive(UpgradeEffect effect)
        {
            return Total(effect) > 0f;
        }

        private float Total(UpgradeEffect effect)
        {
            return _totals[(int)effect];
        }
    }
}
