using System;
using ALS.Core;
using UnityEngine;

namespace ALS.Game
{
    [Serializable]
    public class SkillFx
    {
        [SerializeField]
        private ParticleSystem _shockwave;

        [SerializeField]
        private ParticleSystem _echo;

        [SerializeField]
        private ParticleSystem _explosion;

        [SerializeField]
        private ParticleSystem _blitz;

        [SerializeField]
        private ParticleSystem _revive;

        [SerializeField]
        private ParticleSystem _plantDust;

        [SerializeField]
        private ParticleSystem _releasePuff;

        [SerializeField]
        private Material _hologram;

        private EffectPool _shockwavePool;
        private EffectPool _echoPool;
        private EffectPool _explosionPool;
        private EffectPool _blitzPool;
        private EffectPool _revivePool;
        private EffectPool _plantPool;
        private EffectPool _releasePool;
        private EchoHologram _echoHologram;
        private PlantMarker _plantMarker;

        public void Bind(SkillTuning tuning, ISpawner spawner, SkinnedMeshRenderer[] bodies)
        {
            var poolSize = tuning.EffectPoolSize;
            _echoHologram = new EchoHologram(bodies, _hologram);
            _plantMarker = new PlantMarker(_hologram, tuning);
            _plantPool = new EffectPool(_plantDust, poolSize, spawner);
            _releasePool = new EffectPool(_releasePuff, poolSize, spawner);
            _shockwavePool = new EffectPool(_shockwave, poolSize, spawner);
            _echoPool = new EffectPool(_echo, poolSize, spawner);
            _explosionPool = new EffectPool(_explosion, poolSize, spawner);
            _blitzPool = new EffectPool(_blitz, poolSize, spawner);
            _revivePool = new EffectPool(_revive, poolSize, spawner);
        }

        public void Shockwave(Vector3 point) => _shockwavePool.Play(point, Quaternion.identity);

        public void Echo(Vector3 point, HologramSpec spec)
        {
            _echoPool.Play(point, Quaternion.identity);
            _echoHologram.Show(point, spec);
        }

        public void Plant(Vector3 point)
        {
            _plantPool.Play(point, Quaternion.identity);
            _plantMarker.Plant(point);
        }

        public void Release(Vector3 point)
        {
            _releasePool.Play(point, Quaternion.identity);
            _plantMarker.Release();
        }

        public void Explosion(Vector3 point) => _explosionPool.Play(point, Quaternion.identity);

        public void Blitz(Vector3 point) => _blitzPool.Play(point, Quaternion.identity);

        public void Revive(Vector3 point) => _revivePool.Play(point, Quaternion.identity);

        public void Tick(float deltaTime)
        {
            _echoHologram.Tick(deltaTime);
            _plantMarker.Tick(deltaTime);
            _plantPool.Recycle();
            _releasePool.Recycle();
            _shockwavePool.Recycle();
            _echoPool.Recycle();
            _explosionPool.Recycle();
            _blitzPool.Recycle();
            _revivePool.Recycle();
        }
    }
}
