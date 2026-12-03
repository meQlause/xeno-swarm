namespace ALS.Combat
{
    public readonly struct HitStats
    {
        public HitStats(int baseDamage, float damageBonus, float critChance, float critMultiplier)
        {
            BaseDamage = baseDamage;
            DamageBonus = damageBonus;
            CritChance = critChance;
            CritMultiplier = critMultiplier;
        }

        public int BaseDamage { get; }

        public float DamageBonus { get; }

        public float CritChance { get; }

        public float CritMultiplier { get; }
    }
}
