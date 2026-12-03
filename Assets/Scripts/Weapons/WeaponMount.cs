using ALS.Combat;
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
        private IRandomSource _random;
        private FireTimer _timer;
        private ObjectPool<PlasmaBolt> _bolts;
        private EffectPool _muzzleEffects;
        private EffectPool _hitEffects;

        public void Bind(IAimSource aim, DamageRules rules, IRandomSource random, ISpawner spawner)
        {
            _aim = aim;
            _random = random;
            _timer = new FireTimer(_data.FireRate);
            _muzzleEffects = new EffectPool(_muzzleEffectPrefab, _data.PoolSize, spawner);
            _hitEffects = new EffectPool(_hitEffectPrefab, _data.PoolSize, spawner);
            _bolts = new ObjectPool<PlasmaBolt>(
                () => CreateBolt(rules, spawner),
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
            _muzzleEffects.Recycle();
            _hitEffects.Recycle();
            if (_timer.TryFire(Time.deltaTime, _aim.IsAiming))
            {
                Fire();
            }
        }

        private PlasmaBolt CreateBolt(DamageRules rules, ISpawner spawner)
        {
            var bolt = spawner.Spawn(_boltPrefab);
            bolt.Initialize(_data, rules, _hitEffects, spent => _bolts.Release(spent));
            return bolt;
        }

        private void Fire()
        {
            var direction = SpreadRules.Apply(_aim.AimDirection, _data.SpreadDegrees, _random);
            var origin = _muzzle.position;
            var boltOrigin = new Vector3(origin.x, _data.BoltHeight, origin.z);
            _bolts.Get().Launch(boltOrigin, direction);
            _muzzleEffects.Play(origin, Quaternion.LookRotation(direction));
        }
    }
}
