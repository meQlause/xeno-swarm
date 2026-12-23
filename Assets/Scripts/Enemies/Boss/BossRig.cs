using ALS.Navigation;
using UnityEngine;

namespace ALS.Enemies
{
    internal sealed class BossRig
    {
        internal BossRig(Transform body, Transform muzzle, Transform warningRing, BossSignals signals)
        {
            Body = body;
            Muzzle = muzzle;
            WarningRing = warningRing;
            Signals = signals;
        }

        internal Transform Body { get; }

        internal Transform Muzzle { get; }

        internal Transform WarningRing { get; }

        internal BossSignals Signals { get; }

        internal BossContext Context { get; set; }

        internal FlowLayer Flow { get; set; }

        internal void Fire(AcidSpitter spitter)
        {
            Signals.Spit(Muzzle.position);
            if (Context.TryAimFrom(Muzzle.position, out var aim))
            {
                spitter.Fire(Muzzle.position, aim);
            }
        }
    }
}
