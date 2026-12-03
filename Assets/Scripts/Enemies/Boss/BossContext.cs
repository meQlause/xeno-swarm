using ALS.Combat;
using UnityEngine;

namespace ALS.Enemies
{
    public readonly struct BossContext
    {
        public BossContext(Transform target, IDamageable victim, BossEffects effects)
        {
            Target = target;
            Victim = victim;
            Effects = effects;
        }

        public Transform Target { get; }

        public IDamageable Victim { get; }

        public BossEffects Effects { get; }
    }
}
