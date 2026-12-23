using ALS.Core;
using UnityEngine;

namespace ALS.Weapons
{
    public static class LightningPath
    {
        private const float RiseShare = 0.35f;

        public static void Fill(Vector3[] points, LightningSpan span, IRandomSource random)
        {
            var last = points.Length - 1;
            var travel = span.End - span.Start;
            var side = SideOf(travel);
            var reach = travel.magnitude * span.Sway;
            for (var index = 0; index <= last; index++)
            {
                var ratio = index / (float)last;
                var envelope = Mathf.Sin(ratio * Mathf.PI) * reach;
                var sideways = side * (Swing(random) * envelope);
                var rise = Vector3.up * (Swing(random) * envelope * RiseShare);
                points[index] = span.Start + (travel * ratio) + sideways + rise;
            }

            points[last] = span.End;
        }

        private static float Swing(IRandomSource random) => (random.NextValue() * 2f) - 1f;

        private static Vector3 SideOf(Vector3 travel)
        {
            var side = new Vector3(travel.z, 0f, -travel.x);
            return side.sqrMagnitude > Mathf.Epsilon ? side.normalized : Vector3.right;
        }
    }
}
