using ALS.Core;

namespace ALS.Weapons
{
    public readonly struct FireContext
    {
        public FireContext(WeaponServices services, ISpawner spawner, EffectPool hitEffects, EffectPool blastEffects)
        {
            Services = services;
            Spawner = spawner;
            HitEffects = hitEffects;
            BlastEffects = blastEffects;
        }

        public WeaponServices Services { get; }

        public ISpawner Spawner { get; }

        public EffectPool HitEffects { get; }

        public EffectPool BlastEffects { get; }
    }
}
