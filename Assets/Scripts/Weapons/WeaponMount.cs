using System;
using ALS.Core;
using UnityEngine;
using UnityEngine.Pool;

namespace ALS.Weapons
{
    public class WeaponMount : MonoBehaviour
    {
        private const float PistolChargeSeconds = 0.8f;
        private readonly ChargeTimer _charge = new ChargeTimer();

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
        private HeatGauge _heat;
        private ObjectPool<PlasmaBolt> _bolts;
        private EffectPool _muzzleEffects;
        private EffectPool _hitEffects;
        private WeaponLoadout _loadout;
        private float _reloadSeconds;
        private float _reloadLeft;
        private bool _hasChargedShot;

        public event Action Fired;

        public event Action ReloadStarted;

        public event Action<Vector3, float, DamageKind> Blasted;

        public HeatGauge Heat => _heat;

        public Transform Muzzle => _muzzle;

        public bool IsSuppressed { get; set; }

        public bool IsReloadingNow => _reloadLeft > 0f;

        public bool IsOutOfAmmo => _loadout != null && _loadout.Pistol.IsEmpty;

        public void BindAmmo(WeaponLoadout loadout, float reloadSeconds)
        {
            _loadout = loadout;
            _reloadSeconds = reloadSeconds;
        }

        public void Bind(IAimSource aim, WeaponServices services, ISpawner spawner)
        {
            _aim = aim;
            _services = services.WithBlast(RaiseBlasted);
            _timer = new FireTimer(_data.FireRate);
            _heat = new HeatGauge(_data.HeatPerShot, _data.CoolDelay, _data.CoolRate, _data.OverheatLockSeconds);
            _muzzleEffects = new EffectPool(_muzzleEffectPrefab, _data.PoolSize, spawner);
            _hitEffects = new EffectPool(_hitEffectPrefab, _data.PoolSize, spawner);
            _bolts = new ObjectPool<PlasmaBolt>(
                () => CreateBolt(spawner),
                bolt => bolt.gameObject.SetActive(true),
                bolt => bolt.gameObject.SetActive(false),
                PooledObjects.Destroy,
                false,
                _data.PoolSize,
                _data.PoolSize
            );
        }

        private void Update()
        {
            var deltaTime = Time.deltaTime;
            _timer.SetRate(_data.FireRate * (1f + _services.Stats.FireRateBonus));
            _muzzleEffects.Recycle();
            _hitEffects.Recycle();
            var canShoot = CanShoot(deltaTime);
            if (
                _services.Stats.HasSignature((int)SignatureMod.ChargedShot)
                && _charge.Tick(deltaTime, canShoot, PistolChargeSeconds)
            )
            {
                _hasChargedShot = true;
            }

            if (_timer.TryFire(deltaTime, canShoot) && ConsumeAmmo())
            {
                Fire();
            }
        }

        private bool CanShoot(float deltaTime)
        {
            if (_loadout == null)
            {
                _heat.SetHeatScale(1f - _services.Stats.HeatReduction);
                _heat.Tick(deltaTime);
                return _aim.IsAiming && !_heat.IsLocked && !IsSuppressed;
            }

            if (IsSuppressed)
            {
                _reloadLeft = 0f;
                return false;
            }

            return !IsReloading(deltaTime) && _aim.IsAiming && _loadout.Pistol.Magazine > 0;
        }

        private bool IsReloading(float deltaTime)
        {
            if (_reloadLeft > 0f)
            {
                _reloadLeft -= deltaTime;
                if (_reloadLeft <= 0f)
                {
                    _loadout.ReloadPistol();
                }

                return true;
            }

            if (_loadout.Pistol.Magazine > 0 || !_loadout.Pistol.NeedsReload)
            {
                return false;
            }

            if (_reloadSeconds <= 0f)
            {
                _loadout.ReloadPistol();
                return false;
            }

            _reloadLeft = _reloadSeconds;
            ReloadStarted?.Invoke();
            return true;
        }

        private bool ConsumeAmmo()
        {
            return _loadout == null || _loadout.TryConsumePistol(1);
        }

        private PlasmaBolt CreateBolt(ISpawner spawner)
        {
            var bolt = spawner.Spawn(_boltPrefab);
            bolt.Initialize(_data, _services, _hitEffects, spent => _bolts.Release(spent));
            return bolt;
        }

        private void RaiseBlasted(Vector3 point, float radius, DamageKind kind) => Blasted?.Invoke(point, radius, kind);

        private void Fire()
        {
            var aimed = SpreadRules.Apply(_aim.AimDirection, _data.SpreadDegrees, _services.Random);
            var origin = _muzzle.position;
            var count = 1 + _services.Stats.ExtraBolts;
            var isCharged = _hasChargedShot;
            _hasChargedShot = false;
            var mod =
                _services.Stats.HasSignature((int)SignatureMod.ChargedShot) && isCharged
                    ? SignatureMod.ChargedShot
                    : SignatureMod.None;
            for (var index = 0; index < count; index++)
            {
                var direction = SpreadRules.Fan(aimed, index, count, _data.MultiBoltSpreadDegrees);
                var bolt = _bolts.Get();
                bolt.SetSignature(mod, isCharged);
                bolt.Launch(origin, direction, _aim.Body);
            }

            _muzzleEffects.Play(origin, Quaternion.LookRotation(aimed));
            Fired?.Invoke();
            if (_loadout == null)
            {
                _heat.AddShot();
            }
        }
    }
}
