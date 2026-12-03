using System;
using ALS.Combat;
using ALS.Core;
using UnityEngine;

namespace ALS.Map
{
    public class PropField : MonoBehaviour
    {
        [SerializeField]
        private Barricade[] _barricades;

        [SerializeField]
        private Barrel[] _barrels;

        [SerializeField]
        private Crystal[] _crystals;

        [SerializeField]
        private ParticleSystem _breakPrefab;

        [SerializeField]
        private ParticleSystem _blastPrefab;

        [SerializeField]
        private ParticleSystem _shatterPrefab;

        [SerializeField]
        private int _poolSize = 8;

        private EffectPool _breakEffects;
        private EffectPool _blastEffects;
        private EffectPool _shatterEffects;

        public event Action<Vector3, int> CrystalShattered;

        public event Action<Vector3> BarrelExploded;

        public event Action<Vector3> BarricadeHit;

        public event Action<Vector3> BarricadeBroken;

        public void Bind(Transform player, IDamageable victim, ISpawner spawner)
        {
            _breakEffects = new EffectPool(_breakPrefab, _poolSize, spawner);
            _blastEffects = new EffectPool(_blastPrefab, _poolSize, spawner);
            _shatterEffects = new EffectPool(_shatterPrefab, _poolSize, spawner);
            var context = new BarrelContext(_blastEffects, player, victim);
            foreach (var barricade in _barricades)
            {
                barricade.Bind(_breakEffects);
                barricade.Hit += RaiseBarricadeHit;
                barricade.Broken += RaiseBarricadeBroken;
            }

            foreach (var barrel in _barrels)
            {
                barrel.Bind(context);
                barrel.Exploded += RaiseBarrelExploded;
            }

            foreach (var crystal in _crystals)
            {
                crystal.Bind(_shatterEffects);
                crystal.Shattered += RaiseCrystalShattered;
            }
        }

        private void Update()
        {
            _breakEffects.Recycle();
            _blastEffects.Recycle();
            _shatterEffects.Recycle();
        }

        private void RaiseBarricadeHit(Vector3 position)
        {
            BarricadeHit?.Invoke(position);
        }

        private void RaiseBarricadeBroken(Vector3 position)
        {
            BarricadeBroken?.Invoke(position);
        }

        private void RaiseBarrelExploded(Vector3 position)
        {
            BarrelExploded?.Invoke(position);
        }

        private void RaiseCrystalShattered(Vector3 position, int orbs)
        {
            CrystalShattered?.Invoke(position, orbs);
        }
    }
}
