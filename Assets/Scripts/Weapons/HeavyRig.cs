using ALS.Core;
using UnityEngine;

namespace ALS.Weapons
{
    public readonly struct HeavyRig
    {
        public HeavyRig(IAimSource aim, WeaponServices services, ISpawner spawner, Transform muzzle)
        {
            Aim = aim;
            Services = services;
            Spawner = spawner;
            Muzzle = muzzle;
        }

        public IAimSource Aim { get; }

        public WeaponServices Services { get; }

        public ISpawner Spawner { get; }

        public Transform Muzzle { get; }
    }
}
