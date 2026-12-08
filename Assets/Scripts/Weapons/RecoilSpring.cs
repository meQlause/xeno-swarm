using System;

namespace ALS.Weapons
{
    public class RecoilSpring
    {
        private readonly float _maxOffset;
        private readonly float _recoverySpeed;

        public RecoilSpring(float maxOffset = 0.15f, float recoverySpeed = 12f)
        {
            _maxOffset = Math.Max(0f, maxOffset);
            _recoverySpeed = Math.Max(0f, recoverySpeed);
        }

        public float Offset { get; private set; }

        public void Kick(float distance)
        {
            if (distance <= 0f)
            {
                return;
            }

            Offset = Math.Min(_maxOffset, Offset + distance);
        }

        public void Tick(float deltaTime)
        {
            if (deltaTime <= 0f || Offset <= 0f)
            {
                return;
            }

            Offset = Math.Max(0f, Offset - (_recoverySpeed * deltaTime));
        }

        public void Reset()
        {
            Offset = 0f;
        }
    }
}
