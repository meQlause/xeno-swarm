using UnityEngine;

namespace ALS.Map
{
    public class FallingRock : ShootableHazard
    {
        protected override void Trigger(Vector3 center)
        {
            Blast.Damage(center, Data.Damage);
            if (PropRules.IsWithin(center, Context.Player.position, Data.Radius))
            {
                Context.Victim.ReceiveDamage(HazardBlast.Info(Data.Damage, center, Context.Player.position));
            }
        }
    }
}
