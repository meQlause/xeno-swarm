using ALS.Core;
using UnityEngine;

namespace ALS.Combat
{
    public class DamageRules
    {
        private readonly IRandomSource _random;

        public DamageRules(IRandomSource random)
        {
            _random = random;
        }

        public DamageInfo Roll(HitStats stats, Vector3 point, Vector3 direction)
        {
            var isCrit = _random.NextValue() < stats.CritChance;
            var multiplier = isCrit ? stats.CritMultiplier : 1f;
            var amount = Mathf.RoundToInt(stats.BaseDamage * (1f + stats.DamageBonus) * multiplier);
            return new DamageInfo(amount, isCrit, point, direction).WithTeam(DamageTeam.Players);
        }
    }
}
