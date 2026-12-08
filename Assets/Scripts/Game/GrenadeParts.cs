using ALS.Map;
using UnityEngine;

namespace ALS.Game
{
    public readonly struct GrenadeParts
    {
        public GrenadeParts(Transform thrower, BreakableEffects effects, PropData blastData)
        {
            Thrower = thrower;
            Effects = effects;
            BlastData = blastData;
        }

        public Transform Thrower { get; }

        public BreakableEffects Effects { get; }

        public PropData BlastData { get; }
    }
}
