using UnityEngine;

namespace ALS.Enemies
{
    public static class HeadingTurn
    {
        private const float MinHeadingSqr = 0.0001f;

        public static bool Apply(Transform body, Vector3 heading, float maxDegrees)
        {
            if (heading.sqrMagnitude < MinHeadingSqr)
            {
                return false;
            }

            var goal = Quaternion.LookRotation(heading);
            body.rotation = Quaternion.RotateTowards(body.rotation, goal, maxDegrees);
            return true;
        }
    }
}
