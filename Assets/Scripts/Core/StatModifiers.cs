using System;

namespace ALS.Core
{
    public class StatModifiers
    {
        private readonly float[] _totals = new float[Enum.GetValues(typeof(UpgradeEffect)).Length];

        public float DamageBonus => Total(UpgradeEffect.Damage);

        public float FireRateBonus => Total(UpgradeEffect.FireRate);

        public float MoveSpeedBonus => Total(UpgradeEffect.MoveSpeed);

        public float PickupRadiusBonus => Total(UpgradeEffect.PickupRadius);

        public float CritChanceBonus => Total(UpgradeEffect.CritChance);

        public float RegenPerSecond => Total(UpgradeEffect.Regen);

        public int Pierce => (int)Total(UpgradeEffect.Pierce);

        public int ExtraBolts => (int)Total(UpgradeEffect.ExtraBolt);

        public bool HasExplosion => Total(UpgradeEffect.Explosive) > 0f;

        public void Apply(UpgradeEffect effect, float amount)
        {
            _totals[(int)effect] += amount;
        }

        private float Total(UpgradeEffect effect)
        {
            return _totals[(int)effect];
        }
    }
}
