using System.Collections.Generic;
using ALS.Combat;
using ALS.Core;
using UnityEngine;

namespace ALS.Map
{
    public class HazardBlast
    {
        private readonly HazardData _data;
        private readonly Collider[] _hits;
        private readonly List<Vector3> _points;

        public HazardBlast(HazardData data)
        {
            _data = data;
            _hits = new Collider[data.Capacity];
            _points = new List<Vector3>(data.Capacity);
        }

        public static DamageInfo Info(int amount, Vector3 center, Vector3 target)
        {
            var direction = target - center;
            direction.y = 0f;
            return new DamageInfo(amount, false, target, direction.normalized);
        }

        public void Damage(Vector3 center, int amount)
        {
            var count = Physics.OverlapSphereNonAlloc(center, _data.Radius, _hits, _data.EnemyMask);
            for (var index = 0; index < count; index++)
            {
                if (_hits[index].TryGetComponent<IDamageable>(out var target))
                {
                    target.ReceiveDamage(Info(amount, center, _hits[index].transform.position));
                }
            }
        }

        public void Slow(Vector3 center, float scale, float seconds)
        {
            var count = Physics.OverlapSphereNonAlloc(center, _data.Radius, _hits, _data.EnemyMask);
            for (var index = 0; index < count; index++)
            {
                if (_hits[index].TryGetComponent<IStaggerable>(out var target))
                {
                    target.Stagger(new StaggerImpulse(Vector3.zero, scale, seconds));
                }
            }
        }

        public void SlowCone(Vector3 center, Vector3 forward, float scale, float seconds)
        {
            var cone = _data.Cone;
            var count = Physics.OverlapSphereNonAlloc(center, cone.Range, _hits, _data.EnemyMask);
            for (var index = 0; index < count; index++)
            {
                var isInside = HazardRules.InCone(center, forward, _hits[index].transform.position, cone);
                if (isInside && _hits[index].TryGetComponent<IStaggerable>(out var target))
                {
                    target.Stagger(new StaggerImpulse(Vector3.zero, scale, seconds));
                }
            }
        }

        public void Lure(Vector3 center, float seconds)
        {
            var count = Physics.OverlapSphereNonAlloc(center, _data.Radius, _hits, _data.EnemyMask);
            for (var index = 0; index < count; index++)
            {
                if (_hits[index].TryGetComponent<ILurable>(out var target))
                {
                    target.Lure(center, seconds);
                }
            }
        }

        public void DamageNearest(Vector3 center, int amount)
        {
            var count = Physics.OverlapSphereNonAlloc(center, _data.Radius, _hits, _data.EnemyMask);
            _points.Clear();
            for (var index = 0; index < count; index++)
            {
                _points.Add(_hits[index].transform.position);
            }

            var nearest = DeviceRules.NearestIndex(center, _points, _data.Radius);
            if (nearest >= 0)
            {
                Strike(_hits[nearest], Info(amount, center, _points[nearest]));
            }
        }

        public void Shrapnel(Vector3 center, Vector3 forward)
        {
            var cone = _data.Cone;
            var count = Physics.OverlapSphereNonAlloc(center, cone.Range, _hits, _data.EnemyMask);
            for (var index = 0; index < count; index++)
            {
                var position = _hits[index].transform.position;
                if (HazardRules.InCone(center, forward, position, cone))
                {
                    var hits = HazardRules.ShrapnelHits(Vector3.Distance(center, position), cone.Range, _data.Shards);
                    Strike(_hits[index], Info(hits * _data.Damage, center, position));
                }
            }
        }

        private static void Strike(Collider collider, DamageInfo info)
        {
            if (collider.TryGetComponent<IDamageable>(out var target))
            {
                target.ReceiveDamage(info);
            }
        }
    }
}
