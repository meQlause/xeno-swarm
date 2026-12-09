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

        public void StompAt(Vector3 origin, BossStompData stomp)
        {
            var offset = Vector3.ProjectOnPlane(Target.position - origin, Vector3.up);
            if (offset.sqrMagnitude <= stomp.Radius * stomp.Radius)
            {
                Victim.ReceiveDamage(new DamageInfo(stomp.Damage, false, Target.position, offset.normalized));
            }
        }
    }
}
