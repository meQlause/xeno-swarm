using ALS.Combat;
using UnityEngine;

namespace ALS.Enemies
{
    public readonly struct BossContext
    {
        public BossContext(PlayerTargets targets, BossEffects effects, StrikeStage stage, bool isMirror)
        {
            Targets = targets;
            Effects = effects;
            Stage = stage;
            IsMirror = isMirror;
        }

        public PlayerTargets Targets { get; }

        public BossEffects Effects { get; }

        public StrikeStage Stage { get; }

        public bool IsMirror { get; }

        public bool TryAimFrom(Vector3 origin, out Vector3 direction)
        {
            var hasTarget = Targets.TryGetNearest(origin, out var target);
            direction = hasTarget ? Vector3.ProjectOnPlane(target.Position - origin, Vector3.up).normalized : default;
            return hasTarget;
        }

        public bool TryFindVictim(Vector3 position, float radius, out IDamageable victim)
        {
            for (var index = 0; index < Targets.Count; index++)
            {
                var offset = Targets.PositionAt(index) - position;
                offset.y = 0f;
                if (offset.sqrMagnitude <= radius * radius)
                {
                    victim = Targets.TargetAt(index).Victim;
                    return true;
                }
            }

            victim = null;
            return false;
        }

        public void StompAt(Vector3 origin, BossStompData stomp)
        {
            for (var index = 0; index < Targets.Count; index++)
            {
                var target = Targets.TargetAt(index);
                var offset = Vector3.ProjectOnPlane(target.Position - origin, Vector3.up);
                if (offset.sqrMagnitude <= stomp.Radius * stomp.Radius)
                {
                    target.Victim.ReceiveDamage(
                        new DamageInfo(stomp.Damage, false, target.Position, offset.normalized)
                    );
                }
            }
        }
    }
}
