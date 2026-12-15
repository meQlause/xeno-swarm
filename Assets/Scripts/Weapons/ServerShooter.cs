using ALS.Core;
using UnityEngine;

namespace ALS.Weapons
{
    public class ServerShooter
    {
        private readonly WeaponData _data;
        private readonly ShotLimits _limits;
        private readonly StatModifiers _stats;
        private readonly Transform _avatar;
        private readonly ShotSimulator _simulator;
        private readonly FireGate _gate;
        private readonly HeatGauge _heat;

        public ServerShooter(WeaponData data, ShotLimits limits, WeaponServices services, Transform avatar)
        {
            _data = data;
            _limits = limits;
            _stats = services.Stats;
            _avatar = avatar;
            _simulator = new ShotSimulator(data, services);
            _gate = new FireGate(limits.BurstShots, limits.RateTolerance);
            _heat = new HeatGauge(data.HeatPerShot, data.CoolDelay, data.CoolRate, data.OverheatLockSeconds);
        }

        public void Tick(float deltaTime)
        {
            _heat.SetHeatScale(1f - _stats.HeatReduction);
            _heat.Tick(deltaTime);
        }

        public bool TryShoot(ShotRequest request, float nowSeconds)
        {
            if (
                _heat.IsLocked
                || !ShotRules.IsOriginPlausible(request.Origin, _avatar.position, _limits.MaxOriginDistance)
            )
            {
                return false;
            }

            var rate = _data.FireRate * (1f + _stats.FireRateBonus);
            if (!_gate.TryAccept(nowSeconds, rate))
            {
                return false;
            }

            _simulator.Shoot(request.Origin, ShotRules.DirectionFromYaw(request.YawDegrees), _avatar);
            _heat.AddShot();
            return true;
        }
    }
}
