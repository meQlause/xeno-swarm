using ALS.Core;
using UnityEngine;

namespace ALS.Game
{
    public readonly struct PushSpec
    {
        public PushSpec(float distance, float slowScale, float slowSeconds)
        {
            Distance = distance;
            SlowScale = slowScale;
            SlowSeconds = slowSeconds;
        }

        public float Distance { get; }

        public float SlowScale { get; }

        public float SlowSeconds { get; }

        public StaggerImpulse ToImpulse(Vector3 direction)
        {
            return new StaggerImpulse(direction * Distance, SlowScale, SlowSeconds);
        }
    }
}
