using System;
using ALS.Core;
using UnityEngine;

namespace ALS.Weapons
{
    public class HeavyMount : MonoBehaviour
    {
        private readonly ChargeTimer _charge = new ChargeTimer();
        private readonly SpinUpTimer _spinUp = new SpinUpTimer();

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
        private bool _wasCharging;
        private bool _wasSpinning;

        public event Action Fired;

        public event Action ReloadStarted;

        public event Action<bool, bool> StateChanged;

        public event Action<Vector3, float, DamageKind> Blasted;

        public bool IsReloadingNow => _reloadLeft > 0f;

        public float ReloadSeconds => _data != null ? _data.ReloadSeconds : 0f;

        public bool IsChargeShown => _loadout.IsHeavyActive && _data != null && _data.IsCharged;

        public float ChargeFraction => IsChargeShown ? _charge.Progress(ChargeSeconds()) : 0f;

        public bool IsSpinningNow =>
            _loadout != null
            && _loadout.IsHeavyActive
            && _data != null
            && _data.SpinUpSeconds > 0f
            && _spinUp.Progress > 0f;

        public float SpinProgress => IsSpinningNow ? _spinUp.Progress : 0f;

        public void Bind(HeavyRig rig, WeaponLoadout loadout)
        {
            _rig = rig;
            _loadout = loadout;
            _timer = new FireTimer(1f);
            _muzzleEffects = new EffectPool(_muzzleEffectPrefab, _effectPoolSize, rig.Spawner);
            _hitEffects = new EffectPool(_hitEffectPrefab, _effectPoolSize, rig.Spawner);
            _blastEffects = new EffectPool(_blastEffectPrefab, _effectPoolSize, rig.Spawner);
            var services = rig.Services.WithBlast((pos, radius, kind) => Blasted?.Invoke(pos, radius, kind));
            var context = new FireContext(services, rig.Spawner, _hitEffects, _blastEffects);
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
            if (!_loadout.IsHeavyActive || _fire == null || IsReloading(Time.deltaTime))
            {
                _charge.Tick(Time.deltaTime, false, 1f);
                _spinUp.Tick(Time.deltaTime, false, 1f);
                NotifyState(false, false);
                return;
            }

            if (IsTriggerPulled(Time.deltaTime))
            {
                TryShoot();
            }
        }

        private void SelectWeapon()
        {
            _reloadLeft = 0f;
            _spinUp.Reset();
            NotifyState(false, false);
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
            if (_reloadLeft > 0f)
            {
                ReloadStarted?.Invoke();
            }

            return true;
        }

        private float ChargeSeconds() => _data.ChargeSeconds / (1f + _rig.Services.Stats.FireRateBonus);

        private bool IsTriggerPulled(float deltaTime)
        {
            var isAiming = _rig.Aim.IsAiming;
            if (_data.IsCharged)
            {
                NotifyState(isAiming, false);
                return _charge.Tick(deltaTime, isAiming, ChargeSeconds());
            }

            _timer.SetRate(_data.FireRate * (1f + _rig.Services.Stats.FireRateBonus));
            if (_data.SpinUpSeconds > 0f)
            {
                var isReady = _spinUp.Tick(deltaTime, isAiming, _data.SpinUpSeconds);
                NotifyState(false, isAiming || _spinUp.Progress > 0f);
                return _timer.TryFire(deltaTime, isReady);
            }

            NotifyState(false, false);
            return _timer.TryFire(deltaTime, isAiming);
        }

        private void NotifyState(bool isCharging, bool isSpinning)
        {
            if (isCharging == _wasCharging && isSpinning == _wasSpinning)
            {
                return;
            }

            _wasCharging = isCharging;
            _wasSpinning = isSpinning;
            StateChanged?.Invoke(isCharging, isSpinning);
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
