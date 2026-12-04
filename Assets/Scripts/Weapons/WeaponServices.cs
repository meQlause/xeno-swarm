using ALS.Combat;
using ALS.Core;
using UnityEngine;

namespace ALS.Weapons
{
    public readonly struct WeaponServices
    {
        public WeaponServices(DamageRules rules, IRandomSource random, StatModifiers stats, Transform camera)
        {
            Rules = rules;
            Random = random;
            Stats = stats;
            Camera = camera;
        }

        public DamageRules Rules { get; }

        public IRandomSource Random { get; }

        public StatModifiers Stats { get; }

        public Transform Camera { get; }
    }
}
