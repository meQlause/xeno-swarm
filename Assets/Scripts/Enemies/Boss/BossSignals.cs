using System;
using UnityEngine;

namespace ALS.Enemies
{
    public sealed class BossSignals
    {
        public event Action<Vector3, StoryEnemyKind, int> Summoned;

        public event Action Stomped;

        public event Action<Vector3> Spat;

        public event Action<Vector3> Poisoned;

        internal void Summon(Vector3 center, StoryEnemyKind kind, int count) => Summoned?.Invoke(center, kind, count);

        internal void Stomp() => Stomped?.Invoke();

        internal void Spit(Vector3 muzzle) => Spat?.Invoke(muzzle);

        internal void Poison(Vector3 center) => Poisoned?.Invoke(center);
    }
}
