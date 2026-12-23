using UnityEngine;

namespace ALS.Enemies
{
    internal readonly struct MotorOrder
    {
        internal MotorOrder(AlienIntent intent, Vector3 toTarget, float speed, float turnScale)
        {
            Move = intent.Move;
            Point = intent.Point;
            ToTarget = toTarget;
            Speed = speed * intent.SpeedScale;
            TurnScale = turnScale;
        }

        internal AlienMove Move { get; }

        internal Vector3 Point { get; }

        internal Vector3 ToTarget { get; }

        internal float Speed { get; }

        internal float TurnScale { get; }
    }
}
