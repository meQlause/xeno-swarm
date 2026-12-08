using UnityEngine;

namespace ALS.Map
{
    public class Capacitor : ShootableHazard
    {
        private ChainStrike _strike;

        protected override void Trigger(Vector3 center)
        {
            _strike ??= new ChainStrike(Data);
            _strike.Run(center);
        }
    }
}
