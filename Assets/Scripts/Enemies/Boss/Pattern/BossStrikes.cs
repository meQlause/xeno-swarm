using System.Collections.Generic;
using ALS.Combat;
using ALS.Core;
using UnityEngine;

namespace ALS.Enemies
{
    internal sealed class BossStrikes
    {
        private readonly PlayerTargets _targets;
        private readonly HashSet<IDamageable> _struck = new HashSet<IDamageable>();

        internal BossStrikes(PlayerTargets targets)
        {
            _targets = targets;
        }

        internal bool HasHit { get; private set; }

        internal void Begin()
        {
            _struck.Clear();
            HasHit = false;
        }

        internal void Hit(List<BossArea> areas, int damage)
        {
            for (var index = 0; index < areas.Count; index++)
            {
                Hit(areas[index], damage);
            }
        }

        internal void Hit(BossArea area, int damage)
        {
            for (var index = 0; index < _targets.Count; index++)
            {
                var target = _targets.TargetAt(index);
                if (area.Contains(target.Position) && _struck.Add(target.Victim))
                {
                    var push = Vector3.ProjectOnPlane(target.Position - area.Origin, Vector3.up);
                    HasHit |= Wounds(target.Victim, new DamageInfo(damage, false, target.Position, push.normalized));
                }
            }
        }

        private static bool Wounds(IDamageable victim, DamageInfo blow)
        {
            var body = victim as HealthComponent;
            var before = body != null ? body.Health.Current : 0;
            victim.ReceiveDamage(blow);
            return body == null || body.Health.Current < before;
        }
    }
}
