using ALS.Combat;
using ALS.Core;
using UnityEngine;

namespace ALS.Enemies
{
    public readonly struct CrawlerContext
    {
        public CrawlerContext(Transform target, IDamageable victim, EffectPool deathEffects, EffectPool gibs)
        {
            Target = target;
            Victim = victim;
            DeathEffects = deathEffects;
            Gibs = gibs;
        }

        public Transform Target { get; }

        public IDamageable Victim { get; }

        public EffectPool DeathEffects { get; }

        public EffectPool Gibs { get; }
    }
}
