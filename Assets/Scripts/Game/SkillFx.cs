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
        private Material _hologram;

        private EffectPool _shockwavePool;
        private EffectPool _echoPool;
        private EffectPool _explosionPool;
        private EffectPool _blitzPool;
        private EffectPool _revivePool;
        private EchoHologram _echoHologram;

        public void Bind(int poolSize, ISpawner spawner, SkinnedMeshRenderer[] bodies)
        {
            _echoHologram = new EchoHologram(bodies, _hologram);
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

        public void Explosion(Vector3 point) => _explosionPool.Play(point, Quaternion.identity);

        public void Blitz(Vector3 point) => _blitzPool.Play(point, Quaternion.identity);

        public void Revive(Vector3 point) => _revivePool.Play(point, Quaternion.identity);

        public void Tick(float deltaTime)
        {
            _echoHologram.Tick(deltaTime);
            _shockwavePool.Recycle();
            _echoPool.Recycle();
            _explosionPool.Recycle();
            _blitzPool.Recycle();
            _revivePool.Recycle();
        }
    }
}
