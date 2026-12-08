using UnityEngine;

namespace ALS.Map
{
    public class CryoCanister : ShootableHazard
    {
        protected override void Trigger(Vector3 center)
        {
            Blast.Slow(center, 0f, Data.Seconds);
        }
    }
}
