using System;
using ALS.Core;
using UnityEngine;

namespace ALS.Weapons
{
    public class HeavyMount : MonoBehaviour
    {
        private readonly ChargeTimer _charge = new ChargeTimer();

        [SerializeField]
        private WeaponCatalog _catalog;

        [SerializeField]
        private PlasmaBolt _boltPrefab;

        [SerializeField]
        private PlasmaGrenade _grenadePrefab;

        [SerializeField]
        private ParticleSystem _muzzleEffectPrefab;

        [SerializeField]
        private ParticleSystem _hitEffectPrefab;

        [SerializeField]
        private ParticleSystem _blastEffectPrefab;

        [SerializeField]
        [Min(1)]
        private int _effectPoolSize = 16;

        private HeavyRig _rig;
        private WeaponLoadout _loadout;
        private HeavyArsenal _arsenal;
        private HeavyWeaponData _data;
        private IHeavyFire _fire;
        private FireTimer _timer;

        private EffectPool _muzzleEffects;
        private EffectPool _hitEffects;
        private EffectPool _blastEffects;
        private float _reloadLeft;

        public event Action Fired;

        public bool IsReloadingNow => _reloadLeft > 0f;

        public bool IsChargeShown => _loadout.IsHeavyActive && _data != null && _data.IsCharged;

        public float ChargeFraction => IsChargeShown ? _charge.Progress(ChargeSeconds()) : 0f;

        public void Bind(HeavyRig rig, WeaponLoadout loadout)
        {
            _rig = rig;
            _loadout = loadout;
            _timer = new FireTimer(1f);
            _muzzleEffects = new EffectPool(_muzzleEffectPrefab, _effectPoolSize, rig.Spawner);
            _hitEffects = new EffectPool(_hitEffectPrefab, _effectPoolSize, rig.Spawner);
            _blastEffects = new EffectPool(_blastEffectPrefab, _effectPoolSize, rig.Spawner);
            var context = new FireContext(rig.Services, rig.Spawner, _hitEffects, _blastEffects);
            _arsenal = new HeavyArsenal(_catalog, context, new HeavyPrefabs(_boltPrefab, _grenadePrefab));
            loadout.ActiveChanged += SelectWeapon;
            SelectWeapon();
        }

        private void Update()
        {
            _muzzleEffects.Recycle();
            _hitEffects.Recycle();
            _blastEffects.Recycle();
            _arsenal.Tick(Time.deltaTime);
            if (!_loadout.IsHeavyActive || _fire == null)
            {
                _charge.Tick(Time.deltaTime, false, 1f);
                return;
            }

            if (!IsReloading(Time.deltaTime) && IsTriggerPulled(Time.deltaTime))
            {
                TryShoot();
            }
        }

        private void SelectWeapon()
        {
            _reloadLeft = 0f;
            _data = _catalog.Find(_loadout.HeavyId);
            _fire = _data == null ? null : _arsenal.For(_data.WeaponId);
        }

        private bool IsReloading(float deltaTime)
        {
            if (_reloadLeft > 0f)
            {
                _reloadLeft -= deltaTime;
                if (_reloadLeft <= 0f)
                {
                    _loadout.Reload();
                }

                return true;
            }

            if (_loadout.Magazine >= _data.AmmoPerShot)
            {
                return false;
            }

            _reloadLeft = _loadout.NeedsReload ? _data.ReloadSeconds : 0f;
            return true;
        }

        private float ChargeSeconds()
        {
            return _data.ChargeSeconds / (1f + _rig.Services.Stats.FireRateBonus);
        }

        private bool IsTriggerPulled(float deltaTime)
        {
            if (_data.IsCharged)
            {
                return _charge.Tick(deltaTime, _rig.Aim.IsAiming, ChargeSeconds());
            }

            _timer.SetRate(_data.FireRate * (1f + _rig.Services.Stats.FireRateBonus));
            return _timer.TryFire(deltaTime, _rig.Aim.IsAiming);
        }

        private void TryShoot()
        {
            if (!_loadout.TryConsume(_data.AmmoPerShot))
            {
                return;
            }

            var origin = _rig.Muzzle.position;
            var aim = _rig.Aim.AimDirection;
            _fire.Fire(origin, aim, _rig.Aim.Body);
            _muzzleEffects.Play(origin, Quaternion.LookRotation(aim));
            Fired?.Invoke();
        }
    }
}
