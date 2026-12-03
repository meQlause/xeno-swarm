using UnityEngine;

namespace ALS.Combat
{
    public readonly struct DamageInfo
    {
        public DamageInfo(int amount, bool isCrit, Vector3 point, Vector3 direction)
        {
            Amount = amount;
            IsCrit = isCrit;
            Point = point;
            Direction = direction;
        }

        public int Amount { get; }

        public bool IsCrit { get; }

        public Vector3 Point { get; }

        public Vector3 Direction { get; }
    }
}
