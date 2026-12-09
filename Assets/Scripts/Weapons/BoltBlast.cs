using System;
using ALS.Combat;
using ALS.Core;
using UnityEngine;

namespace ALS.Weapons
{
    public class BoltBlast
    {
        private readonly WeaponData _data;
        private readonly DamageRules _rules;
        private readonly Action<Vector3, float, DamageKind> _onBlast;
        private readonly Collider[] _hits;

        public BoltBlast(WeaponData data, DamageRules rules)
            : this(data, rules, null) { }

        public BoltBlast(WeaponData data, DamageRules rules, Action<Vector3, float, DamageKind> onBlast)
        {
            _data = data;
            _rules = rules;
            _onBlast = onBlast;
            _hits = new Collider[data.BlastCapacity];
        }

        public static bool TryDamageable(Collider collider, out IDamageable target)
        {
            if (collider.TryGetComponent(out target))
            {
                return true;
            }

            var parent = collider.transform.parent;
            return parent != null && parent.TryGetComponent(out target);
        }

        public void Detonate(Vector3 point, float damageBonus)
        {
            DetonateScaled(point, damageBonus, 1f, DamageKind.Plasma);
        }

        public void DetonateScaled(Vector3 point, float damageBonus, float scale, DamageKind kind)
        {
            var radius = _data.BlastRadius * (scale < 1f ? SignatureRules.ClusterRadiusFraction : 1f);
            var damage = Mathf.RoundToInt(_data.Damage * _data.BlastDamageFraction * scale);
            var stats = new HitStats(damage, damageBonus, 0f, 1f);
            var count = Physics.OverlapSphereNonAlloc(point, radius, _hits, _data.BlastMask);
            for (var index = 0; index < count; index++)
            {
                StrikeCollider(_hits[index], point, stats, kind);
            }

            _onBlast?.Invoke(point, radius, kind);
        }

        private void StrikeCollider(Collider collider, Vector3 point, HitStats stats, DamageKind kind)
        {
            if (!TryDamageable(collider, out var target))
            {
                return;
            }

            var direction = collider.transform.position - point;
            direction.y = 0f;
            var info = _rules.Roll(stats, point, direction.normalized).WithKind(kind);
            if (collider.TryGetComponent<IStatusTarget>(out var statusTarget))
            {
                var shatter = ElementCombos.ShatterMultiplier(statusTarget.IsFrozen, true);
                if (shatter > 1f)
                {
                    info = info.WithAmount(Mathf.RoundToInt(info.Amount * shatter));
                }

                statusTarget.ApplyElement(kind, 1f);
            }

            target.ReceiveDamage(info);
        }
    }
}
