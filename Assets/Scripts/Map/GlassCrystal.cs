using UnityEngine;

namespace ALS.Map
{
    public class GlassCrystal : ShootableHazard
    {
        protected override void Trigger(Vector3 center)
        {
            Blast.Shrapnel(center, LastHitDirection);
        }
    }
}
