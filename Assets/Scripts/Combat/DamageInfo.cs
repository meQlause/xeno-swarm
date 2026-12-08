using ALS.Core;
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
            Kind = DamageKind.Plasma;
        }

        private DamageInfo(DamageInfo source, DamageKind kind)
        {
            Amount = source.Amount;
            IsCrit = source.IsCrit;
            Point = source.Point;
            Direction = source.Direction;
            Kind = kind;
        }

        private DamageInfo(DamageInfo source, int amount)
        {
            Amount = amount;
            IsCrit = source.IsCrit;
            Point = source.Point;
            Direction = source.Direction;
            Kind = source.Kind;
        }

        public int Amount { get; }

        public bool IsCrit { get; }

        public Vector3 Point { get; }

        public Vector3 Direction { get; }

        public DamageKind Kind { get; }

        public DamageInfo WithKind(DamageKind kind)
        {
            return new DamageInfo(this, kind);
        }

        public DamageInfo WithAmount(int amount)
        {
            return new DamageInfo(this, amount);
        }
    }
}
