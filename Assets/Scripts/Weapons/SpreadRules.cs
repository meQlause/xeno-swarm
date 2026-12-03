using ALS.Core;
using UnityEngine;

namespace ALS.Weapons
{
    public static class SpreadRules
    {
        public static Vector3 Apply(Vector3 direction, float maxDegrees, IRandomSource random)
        {
            var angle = Mathf.Lerp(-maxDegrees, maxDegrees, random.NextValue());
            return Quaternion.AngleAxis(angle, Vector3.up) * direction;
        }
    }
}
