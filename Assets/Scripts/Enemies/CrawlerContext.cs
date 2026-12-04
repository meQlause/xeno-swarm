using ALS.Combat;
using ALS.Core;
using UnityEngine;

namespace ALS.Enemies
{
    public readonly struct CrawlerContext
    {
        public CrawlerContext(Transform target, IDamageable victim, IMeleeReach reach, CrawlerEffects effects)
        {
            Target = target;
            Victim = victim;
            Reach = reach;
            Effects = effects;
        }

        public Transform Target { get; }

        public IDamageable Victim { get; }

        public IMeleeReach Reach { get; }

        public CrawlerEffects Effects { get; }
    }
}
