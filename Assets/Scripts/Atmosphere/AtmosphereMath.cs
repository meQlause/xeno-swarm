using UnityEngine;

namespace ALS.Atmosphere
{
    public static class AtmosphereMath
    {
        public static Quaternion SunRotation(float elevationDegrees, float azimuthDegrees)
        {
            return Quaternion.Euler(elevationDegrees, azimuthDegrees, 0f);
        }

        public static Vector4 WindVector(WindSettings wind)
        {
            var heading = wind.HeadingDegrees * Mathf.Deg2Rad;
            return new Vector4(Mathf.Sin(heading) * wind.Strength, Mathf.Cos(heading) * wind.Strength, 0f, wind.Speed);
        }

        public static float FlickerFactor(float time, float seed, float depth)
        {
            return 1f - (depth * Mathf.PerlinNoise(time, seed));
        }
    }
}
