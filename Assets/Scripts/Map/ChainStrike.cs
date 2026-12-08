using System.Collections.Generic;
using ALS.Combat;
using UnityEngine;

namespace ALS.Map
{
    public class ChainStrike
    {
        private readonly HazardData _data;
        private readonly Collider[] _hits;
        private readonly List<Vector3> _points;
        private readonly List<int> _order;

        public ChainStrike(HazardData data)
        {
            _data = data;
            _hits = new Collider[data.Capacity];
            _points = new List<Vector3>(data.Capacity);
            _order = new List<int>(data.Chain.MaxTargets);
        }

        public void Run(Vector3 origin)
        {
            var chain = _data.Chain;
            var reach = chain.HopRange * chain.MaxTargets;
            var count = Physics.OverlapSphereNonAlloc(origin, reach, _hits, _data.EnemyMask);
            _points.Clear();
            for (var index = 0; index < count; index++)
            {
                _points.Add(_hits[index].transform.position);
            }

            HazardRules.ChainTargets(origin, _points, chain, _order);
            var isWet = Physics.CheckSphere(origin, _data.Radius, _data.WaterMask);
            var amount = HazardRules.CapacitorDamage(_data.Damage, isWet, _data.WaterMultiplier);
            foreach (var slot in _order)
            {
                if (_hits[slot].TryGetComponent<IDamageable>(out var target))
                {
                    target.ReceiveDamage(HazardBlast.Info(amount, origin, _points[slot]));
                }
            }
        }
    }
}
