using ALS.Combat;
using ALS.Core;
using UnityEngine;

namespace ALS.Enemies
{
    internal abstract class BossMind
    {
        private readonly AcidSpitter _spitter;

        protected BossMind(BossRig rig, AcidSpitter spitter)
        {
            Rig = rig;
            _spitter = spitter;
        }

        internal abstract BossAttack Attack { get; }

        internal abstract bool IsMoving { get; }

        internal virtual bool CanTurn => true;

        internal virtual float SpeedScale => 1f;

        internal virtual IDamageGuard Guard => null;

        protected BossRig Rig { get; }

        internal abstract void Begin();

        internal abstract void Tick(float deltaTime, Vector3 target, float healthShare);

        internal abstract void Stop();

        internal void Mirror(BossCue cue, StrikeLook look)
        {
            if (cue.Kind == BossCueKind.Volley)
            {
                Volley();
            }

            var hasCloud = cue.Kind == BossCueKind.Strike && look != null && look.LeavesCloud;
            for (var index = 0; hasCloud && index < cue.Areas.Count; index++)
            {
                Rig.Signals.Poison(cue.Areas[index].Origin);
            }
        }

        protected void Volley() => Rig.Fire(_spitter);
    }
}
