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
            Team = DamageTeam.Neutral;
        }

        private DamageInfo(DamageInfo source, int amount, DamageKind kind, DamageTeam team)
        {
            Amount = amount;
            IsCrit = source.IsCrit;
            Point = source.Point;
            Direction = source.Direction;
            Kind = kind;
            Team = team;
        }

        public int Amount { get; }

        public bool IsCrit { get; }

        public Vector3 Point { get; }

        public Vector3 Direction { get; }

        public DamageKind Kind { get; }

        public DamageTeam Team { get; }

        public DamageInfo WithKind(DamageKind kind)
        {
            return new DamageInfo(this, Amount, kind, Team);
        }

        public DamageInfo WithAmount(int amount)
        {
            return new DamageInfo(this, amount, Kind, Team);
        }

        public DamageInfo WithTeam(DamageTeam team)
        {
            return new DamageInfo(this, Amount, Kind, team);
        }
    }
}
