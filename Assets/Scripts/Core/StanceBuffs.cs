namespace ALS.Core
{
    public class StanceBuffs
    {
        public float DamageMultiplier { get; set; } = 1f;

        public float FireRateBonus { get; set; }

        public float HeatReduction { get; set; }

        public float MoveScale { get; set; } = 1f;

        public bool IsExplosive { get; set; }

        public bool IsKnockbackImmune { get; set; }

        public void Clear()
        {
            DamageMultiplier = 1f;
            FireRateBonus = 0f;
            HeatReduction = 0f;
            MoveScale = 1f;
            IsExplosive = false;
            IsKnockbackImmune = false;
        }
    }
}
