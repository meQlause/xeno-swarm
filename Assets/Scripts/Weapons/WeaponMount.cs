using System;
using ALS.Core;
using UnityEngine;
using UnityEngine.Pool;

namespace ALS.Weapons
{
    public class WeaponMount : MonoBehaviour
    {
        [SerializeField]
        private WeaponData _data;

        [SerializeField]
        private Transform _muzzle;

        [SerializeField]
        private PlasmaBolt _boltPrefab;

        [SerializeField]
        private ParticleSystem _muzzleEffectPrefab;

        [SerializeField]
        private ParticleSystem _hitEffectPrefab;

        private IAimSource _aim;
        private WeaponServices _services;
        private FireTimer _timer;
        private ObjectPool<PlasmaBolt> _bolts;
        private EffectPool _muzzleEffects;
        private EffectPool _hitEffects;

        public event Action Fired;

        public void Bind(IAimSource aim, WeaponServices services, ISpawner spawner)
        {
            _aim = aim;
            _services = services;
            _timer = new FireTimer(_data.FireRate);
            _muzzleEffects = new EffectPool(_muzzleEffectPrefab, _data.PoolSize, spawner);
            _hitEffects = new EffectPool(_hitEffectPrefab, _data.PoolSize, spawner);
            _bolts = new ObjectPool<PlasmaBolt>(
                () => CreateBolt(spawner),
                bolt => bolt.gameObject.SetActive(true),
                bolt => bolt.gameObject.SetActive(false),
                bolt => Destroy(bolt.gameObject),
                false,
                _data.PoolSize,
                _data.PoolSize
            );
        }

        private void Update()
        {
            _timer.SetRate(_data.FireRate * (1f + _services.Stats.FireRateBonus));
            _muzzleEffects.Recycle();
            _hitEffects.Recycle();
            if (_timer.TryFire(Time.deltaTime, _aim.IsAiming))
            {
                Fire();
            }
        }

        private PlasmaBolt CreateBolt(ISpawner spawner)
        {
            var bolt = spawner.Spawn(_boltPrefab);
            bolt.Initialize(_data, _services, _hitEffects, spent => _bolts.Release(spent));
            return bolt;
        }

        private void Fire()
        {
            var aimed = SpreadRules.Apply(_aim.AimDirection, _data.SpreadDegrees, _services.Random);
            var origin = _muzzle.position;
            var boltOrigin = new Vector3(origin.x, _data.BoltHeight, origin.z);
            var count = 1 + _services.Stats.ExtraBolts;
            for (var index = 0; index < count; index++)
            {
                var direction = SpreadRules.Fan(aimed, index, count, _data.MultiBoltSpreadDegrees);
                _bolts.Get().Launch(boltOrigin, direction);
            }

            _muzzleEffects.Play(origin, Quaternion.LookRotation(aimed));
            Fired?.Invoke();
        }
    }
}
