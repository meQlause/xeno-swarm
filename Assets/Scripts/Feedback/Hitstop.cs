using System;
using ALS.Core;

namespace ALS.Feedback
{
    public class Hitstop
    {
        private readonly TimeScaleController _scale;
        private readonly float _stopScale;
        private float _remaining;

        public Hitstop(TimeScaleController scale, float stopScale)
        {
            _scale = scale;
            _stopScale = stopScale;
        }

        public bool IsActive => _remaining > 0f;

        public void Request(float seconds)
        {
            _remaining = Math.Max(_remaining, seconds);
            if (IsActive)
            {
                _scale.Request(TimeScaleSource.Hitstop, _stopScale);
            }
        }

        public void Tick(float unscaledDeltaTime)
        {
            if (!IsActive)
            {
                return;
            }

            _remaining -= unscaledDeltaTime;
            if (!IsActive)
            {
                _scale.Release(TimeScaleSource.Hitstop);
            }
        }
    }
}
