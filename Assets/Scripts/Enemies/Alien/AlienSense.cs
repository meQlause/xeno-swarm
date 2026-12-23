using UnityEngine;

namespace ALS.Enemies
{
    internal readonly struct AlienSense
    {
        internal AlienSense(float deltaTime, Transform body, Vector3 toTarget)
        {
            DeltaTime = deltaTime;
            Position = body.position;
            Forward = body.forward;
            ToTarget = toTarget;
            Distance = toTarget.magnitude;
        }

        internal float DeltaTime { get; }

        internal Vector3 Position { get; }

        internal Vector3 Forward { get; }

        internal Vector3 ToTarget { get; }

        internal float Distance { get; }
    }
}
