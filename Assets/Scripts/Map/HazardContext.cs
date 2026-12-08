using ALS.Combat;
using ALS.Core;
using UnityEngine;

namespace ALS.Map
{
    public readonly struct HazardContext
    {
        public HazardContext(EffectPool effects, Transform player, IDamageable victim, Health playerHealth)
        {
            Effects = effects;
            Player = player;
            Victim = victim;
            PlayerHealth = playerHealth;
        }

        public EffectPool Effects { get; }

        public Transform Player { get; }

        public IDamageable Victim { get; }

        public Health PlayerHealth { get; }
    }
}
