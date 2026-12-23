using ALS.Core;

namespace ALS.Weapons
{
    public readonly struct FireContext
    {
        public FireContext(WeaponServices services, ISpawner spawner, ShotEffects effects)
        {
            Services = services;
            Spawner = spawner;
            Effects = effects;
        }

        public WeaponServices Services { get; }

        public ISpawner Spawner { get; }

        public ShotEffects Effects { get; }
    }
}
