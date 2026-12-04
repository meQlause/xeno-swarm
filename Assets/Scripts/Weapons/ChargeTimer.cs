using UnityEngine;

namespace ALS.Weapons
{
    public class ChargeTimer
    {
        private float _charged;

        public float Progress(float seconds)
        {
            return seconds > 0f ? Mathf.Clamp01(_charged / seconds) : 0f;
        }

        public bool Tick(float deltaTime, bool isHeld, float seconds)
        {
            if (!isHeld)
            {
                _charged = 0f;
                return false;
            }

            _charged += deltaTime;
            if (_charged < seconds)
            {
                return false;
            }

            _charged = 0f;
            return true;
        }
    }
}
