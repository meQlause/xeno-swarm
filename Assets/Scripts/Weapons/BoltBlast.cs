using ALS.Combat;
using UnityEngine;

namespace ALS.Weapons
{
    public class BoltBlast
    {
        private readonly WeaponData _data;
        private readonly DamageRules _rules;
        private readonly Collider[] _hits;

        public BoltBlast(WeaponData data, DamageRules rules)
        {
            _data = data;
            _rules = rules;
            _hits = new Collider[data.BlastCapacity];
        }

        public void Detonate(Vector3 point, float damageBonus)
        {
            var damage = Mathf.RoundToInt(_data.Damage * _data.BlastDamageFraction);
            var stats = new HitStats(damage, damageBonus, 0f, 1f);
            var count = Physics.OverlapSphereNonAlloc(point, _data.BlastRadius, _hits, _data.BlastMask);
            for (var index = 0; index < count; index++)
            {
                if (_hits[index].TryGetComponent<IDamageable>(out var target))
                {
                    var direction = _hits[index].transform.position - point;
                    direction.y = 0f;
                    target.ReceiveDamage(_rules.Roll(stats, point, direction.normalized));
                }
            }
        }
    }
}
