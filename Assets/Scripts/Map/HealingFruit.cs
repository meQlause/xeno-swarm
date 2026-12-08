using ALS.Combat;
using UnityEngine;

namespace ALS.Map
{
    public class HealingFruit : ShootableHazard
    {
        protected override void Trigger(Vector3 center)
        {
            var health = Context.PlayerHealth;
            health.Heal(HealRules.Amount(health.Max, Data.HealFraction));
        }
    }
}
