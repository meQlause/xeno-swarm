using System;
using System.Collections.Generic;
using ALS.Core;
using UnityEngine;
using UnityEngine.Pool;

namespace ALS.Weapons
{
    public class MineFire : IHeavyFire, IHeavyTicker
    {
        private const float DeployOffset = 0.8f;

        private readonly HeavyWeaponData _data;
        private readonly FireContext _context;
        private readonly ObjectPool<ProximityMine> _pool;
        private readonly List<ProximityMine> _active;
        private readonly float[] _ages;

        public MineFire(HeavyWeaponData data, FireContext context)
        {
            _data = data;
            _context = context;
            var maxActive = Math.Max(1, data.MaxActiveMines);
            var capacity = Math.Max(maxActive + 2, data.Bolt.PoolSize);
            _active = new List<ProximityMine>(capacity);
            _ages = new float[capacity];
            _pool = new ObjectPool<ProximityMine>(
                Create,
                mine => mine.gameObject.SetActive(true),
                mine => mine.gameObject.SetActive(false),
                PooledObjects.Destroy,
                false,
                capacity,
                capacity
            );
        }

        public void Fire(Vector3 origin, Vector3 aim, Transform shooter)
        {
            EvictExcess();
            var flatAim = new Vector3(aim.x, 0f, aim.z).normalized;
            var basePosition = shooter != null ? shooter.position : origin;
            var place = basePosition + (flatAim * DeployOffset);
            var mine = _pool.Get();
            mine.Arm(place, _context.Services.Stats.DamageBonus);
            _active.Add(mine);
        }

        public void Tick(float deltaTime)
        {
            for (var index = _active.Count - 1; index >= 0; index--)
            {
                if (_active[index].Tick(deltaTime))
                {
                    _active.RemoveAt(index);
                }
            }
        }

        private void EvictExcess()
        {
            var evict = MineFieldRules.EvictCount(_active.Count, _data.MaxActiveMines);
            for (var step = 0; step < evict; step++)
            {
                for (var index = 0; index < _active.Count; index++)
                {
                    _ages[index] = _active[index].Age;
                }

                var oldest = MineFieldRules.OldestIndex(new ReadOnlySpan<float>(_ages, 0, _active.Count));
                if (oldest < 0)
                {
                    break;
                }

                var mine = _active[oldest];
                _active.RemoveAt(oldest);
                mine.Detonate();
            }
        }

        private ProximityMine Create()
        {
            var mine = new GameObject("ProximityMine", typeof(ProximityMine)).GetComponent<ProximityMine>();
            mine.Initialize(_data, _context, spent => _pool.Release(spent));
            return mine;
        }
    }
}
