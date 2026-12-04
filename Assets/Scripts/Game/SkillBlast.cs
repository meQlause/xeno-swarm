using ALS.Combat;
using ALS.Core;
using UnityEngine;

namespace ALS.Game
{
    public class SkillBlast
    {
        private readonly LayerMask _mask;
        private readonly Collider[] _hits;

        public SkillBlast(LayerMask mask, int capacity)
        {
            _mask = mask;
            _hits = new Collider[capacity];
        }

        public void Push(Vector3 center, float radius, PushSpec spec)
        {
            var count = Physics.OverlapSphereNonAlloc(center, radius, _hits, _mask);
            for (var index = 0; index < count; index++)
            {
                if (_hits[index].TryGetComponent<IStaggerable>(out var target))
                {
                    target.Stagger(spec.ToImpulse(Away(center, _hits[index])));
                }
            }
        }

        public void Hurt(Vector3 center, float radius, int damage)
        {
            var count = Physics.OverlapSphereNonAlloc(center, radius, _hits, _mask);
            for (var index = 0; index < count; index++)
            {
                if (_hits[index].TryGetComponent<IDamageable>(out var target))
                {
                    var direction = Away(center, _hits[index]);
                    target.ReceiveDamage(new DamageInfo(damage, false, _hits[index].transform.position, direction));
                }
            }
        }

        public void Lure(Vector3 center, float radius, float seconds)
        {
            var count = Physics.OverlapSphereNonAlloc(center, radius, _hits, _mask);
            for (var index = 0; index < count; index++)
            {
                if (_hits[index].TryGetComponent<ILurable>(out var target))
                {
                    target.Lure(center, seconds);
                }
            }
        }

        private static Vector3 Away(Vector3 center, Collider collider)
        {
            var away = collider.transform.position - center;
            away.y = 0f;
            return away.normalized;
        }
    }
}
