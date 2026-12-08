using ALS.Combat;
using UnityEngine;

namespace ALS.Map
{
    public class GrenadeBlast
    {
        private readonly PropData _data;
        private readonly Collider[] _hits;

        public GrenadeBlast(PropData data)
        {
            _data = data;
            _hits = new Collider[data.BlastCapacity];
        }

        public void Detonate(Vector3 center)
        {
            Hurt(center, _data.EnemyMask);
            Hurt(center, _data.PropMask);
            Hurt(center, _data.BreakableMask);
        }

        private void Hurt(Vector3 center, LayerMask mask)
        {
            var count = Physics.OverlapSphereNonAlloc(center, _data.BlastRadius, _hits, mask);
            for (var index = 0; index < count; index++)
            {
                if (_hits[index].TryGetComponent<IDamageable>(out var target))
                {
                    var direction = _hits[index].transform.position - center;
                    direction.y = 0f;
                    target.ReceiveDamage(
                        new DamageInfo(_data.EnemyDamage, false, _hits[index].transform.position, direction.normalized)
                    );
                }
            }
        }
    }
}
