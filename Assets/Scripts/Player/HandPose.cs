using UnityEngine;

namespace ALS.Player
{
    public readonly struct HandPose
    {
        public HandPose(Vector3 position, Quaternion rotation, Vector3 elbow)
        {
            Position = position;
            Rotation = rotation;
            Elbow = elbow;
        }

        public Vector3 Position { get; }

        public Quaternion Rotation { get; }

        public Vector3 Elbow { get; }

        public static HandPose Blend(HandPose from, HandPose toward, float weight)
        {
            return new HandPose(
                Vector3.Lerp(from.Position, toward.Position, weight),
                Quaternion.Slerp(from.Rotation, toward.Rotation, weight),
                Vector3.Lerp(from.Elbow, toward.Elbow, weight)
            );
        }

        public HandPose Following(HandPose lead, HandPose moved)
        {
            var turn = moved.Rotation * Quaternion.Inverse(lead.Rotation);
            return new HandPose(moved.Position + (turn * (Position - lead.Position)), turn * Rotation, Elbow);
        }
    }
}
