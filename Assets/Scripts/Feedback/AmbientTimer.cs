using UnityEngine;

namespace ALS.Feedback
{
    public class AmbientTimer
    {
        public const float VarianceFraction = 0.3f;

        private const float MinPeriod = 0.1f;
        private const float SteamPeriod = 9f;
        private const float SparkPeriod = 3.5f;
        private const float SmokePeriod = 2.2f;
        private const float FirePeriod = 0.45f;
        private const float SporePeriod = 3.2f;
        private const float DripPeriod = 1.8f;

        private float _elapsed;
        private float _phase;

        public AmbientTimer(float basePeriod, int seed)
        {
            var random = new System.Random(seed);
            var safeBase = Mathf.Max(MinPeriod, basePeriod);
            var delta = ((float)random.NextDouble() * 2f) - 1f;
            var jitter = 1f + (delta * VarianceFraction);
            Period = Mathf.Max(MinPeriod, safeBase * jitter);
            _elapsed = (float)random.NextDouble() * Period;
            _phase = _elapsed / Period;
            Pulse01 = ComputePulse(_phase);
        }

        public float Period { get; }
        public float Pulse01 { get; private set; }

        public static float DefaultPeriodFor(AmbientKind kind)
        {
            return kind switch
            {
                AmbientKind.SmokeColumn => SmokePeriod,
                AmbientKind.FlickeringFire => FirePeriod,
                AmbientKind.SteamVent => SteamPeriod,
                AmbientKind.SparkingCable => SparkPeriod,
                AmbientKind.DriftingSpores => SporePeriod,
                AmbientKind.DrippingWater => DripPeriod,
                _ => SmokePeriod,
            };
        }

        public bool Tick(float deltaTime)
        {
            var step = Mathf.Max(0f, deltaTime);
            _elapsed += step;
            _phase += step / Period;
            Pulse01 = ComputePulse(_phase);
            if (_elapsed < Period)
            {
                return false;
            }

            _elapsed %= Period;
            return true;
        }

        private static float ComputePulse(float phase)
        {
            return 0.5f + (0.5f * Mathf.Sin(phase * Mathf.PI * 2f));
        }
    }
}
