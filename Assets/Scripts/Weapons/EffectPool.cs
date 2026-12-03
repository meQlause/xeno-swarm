using System.Collections.Generic;
using ALS.Core;
using UnityEngine;
using UnityEngine.Pool;

namespace ALS.Weapons
{
    public class EffectPool
    {
        private readonly ObjectPool<ParticleSystem> _pool;
        private readonly List<ParticleSystem> _live;

        public EffectPool(ParticleSystem prefab, int size, ISpawner spawner)
        {
            _live = new List<ParticleSystem>(size);
            _pool = new ObjectPool<ParticleSystem>(
                () => spawner.Spawn(prefab),
                effect => effect.gameObject.SetActive(true),
                effect => effect.gameObject.SetActive(false),
                effect => Object.Destroy(effect.gameObject),
                false,
                size,
                size
            );
        }

        public void Play(Vector3 position, Quaternion rotation)
        {
            var effect = _pool.Get();
            effect.transform.SetPositionAndRotation(position, rotation);
            _live.Add(effect);
        }

        public void Recycle()
        {
            for (var index = _live.Count - 1; index >= 0; index--)
            {
                var effect = _live[index];
                if (effect.IsAlive(true))
                {
                    continue;
                }

                _live.RemoveAt(index);
                _pool.Release(effect);
            }
        }
    }
}
