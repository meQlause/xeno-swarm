using System;
using ALS.Core;
using UnityEngine;

namespace ALS.Enemies
{
    public sealed class BossSignals
    {
        public event Action<Vector3, StoryEnemyKind, int> Summoned;

        public event Action Stomped;

        public event Action<BossCue> Cued;

        public event Action<Vector3> Poisoned;

        internal void Summon(Vector3 center, StoryEnemyKind kind, int count) => Summoned?.Invoke(center, kind, count);

        internal void Stomp() => Stomped?.Invoke();

        internal void Cue(BossCue cue) => Cued?.Invoke(cue);

        internal void Poison(Vector3 center) => Poisoned?.Invoke(center);
    }
}
