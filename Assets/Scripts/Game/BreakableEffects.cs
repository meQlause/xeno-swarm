using System.Collections.Generic;
using ALS.Audio;
using ALS.Core;
using ALS.Map;
using UnityEngine;

namespace ALS.Game
{
    public class BreakableEffects
    {
        private const int SharedPoolSize = 6;
        private readonly Dictionary<BreakableData, EffectPool> _debris = new Dictionary<BreakableData, EffectPool>();
        private readonly List<EffectPool> _pools = new List<EffectPool>();
        private readonly ISpawner _spawner;
        private readonly SfxPlayer _sfx;

        public BreakableEffects(ISpawner spawner, SfxPlayer sfx, ParticleSystem blastPrefab, ParticleSystem hatchPrefab)
        {
            _spawner = spawner;
            _sfx = sfx;
            Blast = Register(blastPrefab);
            Hatch = Register(hatchPrefab);
        }

        public EffectPool Blast { get; }

        public EffectPool Hatch { get; }

        public EffectPool DebrisFor(BreakableData data)
        {
            if (!_debris.TryGetValue(data, out var pool))
            {
                pool = Register(data.DebrisPrefab, data.PoolSize);
                _debris[data] = pool;
            }

            return pool;
        }

        public void Recycle()
        {
            foreach (var pool in _pools)
            {
                pool.Recycle();
            }
        }

        public void PlaySound(BreakKind kind, Vector3 position)
        {
            _sfx.Play(BreakSounds.Break(kind), position);
        }

        public void PlayHitSound(BreakKind kind, Vector3 position)
        {
            _sfx.Play(BreakSounds.Hit(kind), position);
        }

        public void PlayBlastSound(Vector3 position)
        {
            _sfx.Play(SoundId.Explosion, position);
        }

        public void PlayHatchSound(Vector3 position)
        {
            _sfx.Play(SoundId.BurrowRumble, position);
        }

        private EffectPool Register(ParticleSystem prefab, int size = SharedPoolSize)
        {
            var pool = new EffectPool(prefab, size, _spawner);
            _pools.Add(pool);
            return pool;
        }
    }
}
