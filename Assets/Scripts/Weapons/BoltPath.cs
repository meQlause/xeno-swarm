using UnityEngine;

namespace ALS.Weapons
{
    public readonly struct BoltPath
    {
        public BoltPath(Vector3 origin, Vector3 direction, float distance)
        {
            Origin = origin;
            Direction = direction;
            Distance = distance;
        }

        public Vector3 Origin { get; }

        public Vector3 Direction { get; }

        public float Distance { get; }
    }
}
