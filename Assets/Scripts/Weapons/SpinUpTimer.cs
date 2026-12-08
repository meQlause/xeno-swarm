using System;

namespace ALS.Weapons
{
    public class SpinUpTimer
    {
        public float Progress { get; private set; }

        public bool IsReady => Progress >= 1f;

        public bool Tick(float deltaTime, bool isHeld, float spinSeconds)
        {
            if (spinSeconds <= 0f)
            {
                Progress = isHeld ? 1f : 0f;
                return isHeld;
            }

            if (deltaTime <= 0f)
            {
                return IsReady;
            }

            var step = deltaTime / spinSeconds;
            Progress = isHeld ? Math.Min(1f, Progress + step) : Math.Max(0f, Progress - step);
            return IsReady;
        }

        public void Reset()
        {
            Progress = 0f;
        }
    }
}
