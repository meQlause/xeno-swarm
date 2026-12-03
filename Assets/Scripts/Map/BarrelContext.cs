using ALS.Combat;
using ALS.Core;
using UnityEngine;

namespace ALS.Map
{
    public readonly struct BarrelContext
    {
        public BarrelContext(EffectPool effects, Transform player, IDamageable victim)
        {
            Effects = effects;
            Player = player;
            Victim = victim;
        }

        public EffectPool Effects { get; }

        public Transform Player { get; }

        public IDamageable Victim { get; }
    }
}
