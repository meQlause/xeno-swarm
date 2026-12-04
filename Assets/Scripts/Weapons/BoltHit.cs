using UnityEngine;

namespace ALS.Weapons
{
    public readonly struct BoltHit
    {
        public BoltHit(RaycastHit hit, Vector3 travel)
        {
            Collider = hit.collider;
            Point = hit.point;
            Normal = hit.normal;
            Travel = travel;
        }

        public Collider Collider { get; }

        public Vector3 Point { get; }

        public Vector3 Normal { get; }

        public Vector3 Travel { get; }
    }
}
