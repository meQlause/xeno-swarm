using ALS.Combat;
using ALS.Core;

namespace ALS.Weapons
{
    public readonly struct WeaponServices
    {
        public WeaponServices(DamageRules rules, IRandomSource random, StatModifiers stats)
        {
            Rules = rules;
            Random = random;
            Stats = stats;
        }

        public DamageRules Rules { get; }

        public IRandomSource Random { get; }

        public StatModifiers Stats { get; }
    }
}
