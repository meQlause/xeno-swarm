using System;
using System.Collections.Generic;
using ALS.Core;
using UnityEngine;

namespace ALS.Weapons
{
    public class EffectLibrary
    {
        private readonly Dictionary<ParticleSystem, EffectPool> _byPrefab =
            new Dictionary<ParticleSystem, EffectPool>();
        private readonly List<EffectPool> _pools = new List<EffectPool>();
        private readonly Func<ParticleSystem, EffectPool> _create;

        public EffectLibrary(int poolSize, ISpawner spawner)
        {
            _create = prefab => new EffectPool(prefab, poolSize, spawner);
        }

        public EffectPool For(ParticleSystem prefab)
        {
            if (_byPrefab.TryGetValue(prefab, out var pool))
            {
                return pool;
            }

            pool = _create(prefab);
            _byPrefab[prefab] = pool;
            _pools.Add(pool);
            return pool;
        }

        public void Recycle()
        {
            for (var index = 0; index < _pools.Count; index++)
            {
                _pools[index].Recycle();
            }
        }
    }
}
