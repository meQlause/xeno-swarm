using UnityEngine;

namespace ALS.Core
{
    public readonly struct GhostFrame
    {
        public const int MaxId = ushort.MaxValue;
        public const int BossId = 0;

        public GhostFrame(int id, GhostTag tag, Vector3 position, float yawDegrees)
        {
            Key = id;
            Tag = tag;
            Position = position;
            YawDegrees = yawDegrees;
        }

        public int Key { get; }

        public GhostTag Tag { get; }

        public Vector3 Position { get; }

        public float YawDegrees { get; }

        public static int NextId(int id) => (id % MaxId) + 1;
    }
}
