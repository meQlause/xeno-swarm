using ALS.Core;
using ALS.Weapons;
using UnityEngine;

namespace ALS.Game
{
    public class ServerHeavy
    {
        private readonly HeavyFireSet _fires;
        private readonly ShotLimits _limits;
        private readonly StatModifiers _stats;
        private readonly HeavyAmmoLedger _ledger = new HeavyAmmoLedger(new WeaponLoadout(new StoryInventory()));
        private HeavyWeaponData _data;
        private FireGate _gate;

        public ServerHeavy(HeavyFireSet fires, ShotLimits limits, StatModifiers stats)
        {
            _fires = fires;
            _limits = limits;
            _stats = stats;
        }

        public bool HasWeapon => _data != null;

        public string WeaponId => HasWeapon ? _data.WeaponId : string.Empty;

        public void Equip(HeavyWeaponData weapon)
        {
            if (weapon == null)
            {
                return;
            }

            WaveWeaponChoice.EquipWeapon(_ledger.Loadout, weapon);
            _ledger.CancelReload();
            _gate = new FireGate(_limits.BurstShots, _limits.RateTolerance);
            _data = weapon;
        }

        public bool TryRefill() => HasWeapon && _ledger.Loadout.Refill();

        public void Clear()
        {
            _ledger.Loadout.Clear();
            _ledger.CancelReload();
            _data = null;
        }

        public void Tick(float deltaTime)
        {
            _ledger.Tick(deltaTime);
            _fires.Tick(deltaTime);
        }

        public bool TryShoot(ShotRequest request, float nowSeconds, Transform avatar)
        {
            if (!HasWeapon || !ShotRules.IsOriginPlausible(request.Origin, avatar.position, _limits.MaxOriginDistance))
            {
                return false;
            }

            if (!_gate.TryAccept(nowSeconds, _data.ShotsPerSecond(_stats.FireRateBonus)))
            {
                return false;
            }

            if (!_ledger.TrySpend(_data.AmmoPerShot, _data.ReloadSeconds))
            {
                return false;
            }

            _fires.For(_data.WeaponId).Fire(request.Origin, ShotRules.DirectionFromYaw(request.YawDegrees), avatar);
            return true;
        }
    }
}
