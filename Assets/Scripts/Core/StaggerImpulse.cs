using UnityEngine;

namespace ALS.Core
{
    public readonly struct StaggerImpulse
    {
        public StaggerImpulse(Vector3 push, float slowScale, float slowSeconds)
        {
            Push = push;
            SlowScale = slowScale;
            SlowSeconds = slowSeconds;
        }

        public Vector3 Push { get; }

        public float SlowScale { get; }

        public float SlowSeconds { get; }
    }
}
