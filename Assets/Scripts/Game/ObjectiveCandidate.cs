using UnityEngine;

namespace ALS.Game
{
    public readonly struct ObjectiveCandidate
    {
        public ObjectiveCandidate(Vector3 position, bool isAvailable, bool isExit, bool isGatedExit)
        {
            Position = position;
            IsAvailable = isAvailable;
            IsExit = isExit;
            IsGatedExit = isGatedExit;
        }

        public Vector3 Position { get; }

        public bool IsAvailable { get; }

        public bool IsExit { get; }

        public bool IsGatedExit { get; }
    }
}
