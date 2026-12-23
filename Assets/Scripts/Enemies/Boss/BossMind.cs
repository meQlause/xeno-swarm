using ALS.Combat;
using UnityEngine;

namespace ALS.Enemies
{
    internal abstract class BossMind
    {
        internal abstract BossAttack Attack { get; }

        internal abstract bool IsMoving { get; }

        internal virtual bool CanTurn => true;

        internal virtual float SpeedScale => 1f;

        internal virtual IDamageGuard Guard => null;

        internal abstract void Begin();

        internal abstract void Tick(float deltaTime, Vector3 target, float healthShare);

        internal abstract void Stop();
    }
}
