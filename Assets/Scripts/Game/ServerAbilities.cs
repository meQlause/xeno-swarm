using ALS.Core;
using ALS.Player;
using ALS.Weapons;
using UnityEngine;

namespace ALS.Game
{
    public class ServerAbilities
    {
        private readonly PlayerMelee _melee;
        private readonly FireGate _meleeGate;
        private readonly DodgeStateMachine _dodge;
        private readonly DodgeData _dodgeData;
        private readonly ShotLimits _limits;
        private readonly StatModifiers _stats;

        public ServerAbilities(PlayerMelee melee, DodgeData dodgeData, ShotLimits limits, StatModifiers stats)
        {
            _melee = melee;
            _dodgeData = dodgeData;
            _limits = limits;
            _stats = stats;
            _meleeGate = new FireGate(limits.MeleeBurstStrikes, limits.RateTolerance);
            var timing = dodgeData.ToTiming();
            DodgeInvulnerableSeconds = timing.Anticipation + timing.Airborne;
            var relaxed = new DodgeTiming(
                timing.Anticipation,
                timing.Airborne,
                timing.Landing,
                timing.Cooldown / limits.RateTolerance
            );
            _dodge = new DodgeStateMachine(relaxed);
        }

        public float DodgeInvulnerableSeconds { get; }

        public void Tick(float deltaTime) => _dodge.Tick(deltaTime);

        public void Reset() => _dodge.Reset();

        public bool TryMelee(ShotRequest request, float nowSeconds, Transform avatar)
        {
            var isPlausible = ShotRules.IsOriginPlausible(request.Origin, avatar.position, _limits.MaxOriginDistance);
            if (!isPlausible || !_meleeGate.TryAccept(nowSeconds, 1f / _melee.CooldownSeconds))
            {
                return false;
            }

            _melee.Strike(avatar.position, ShotRules.DirectionFromYaw(request.YawDegrees));
            return true;
        }

        public bool TryDodge()
        {
            _dodge.SetCooldownReduction(_stats.RollCooldownReduction);
            _dodge.SetCharges(_stats.IsActive(UpgradeEffect.FlickerRoll) ? _dodgeData.FlickerCharges : 1);
            return _dodge.TryStart();
        }
    }
}
