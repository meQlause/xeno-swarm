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

        public static Vector3 Fan(Vector3 direction, int index, int count, float stepDegrees)
        {
            var angle = (index - ((count - 1) * 0.5f)) * stepDegrees;
            return Quaternion.AngleAxis(angle, Vector3.up) * direction;
        }
    }
}
