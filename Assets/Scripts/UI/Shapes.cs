using UnityEngine;

namespace ALS.UI
{
    internal static class Shapes
    {
        public static float Disc(Vector2 spot, Vector2 middle, float radius) => radius - (spot - middle).magnitude;

        public static float Box(Vector2 spot, Vector2 middle, Vector2 half)
        {
            var offset = spot - middle;
            return Mathf.Min(half.x - Mathf.Abs(offset.x), half.y - Mathf.Abs(offset.y));
        }

        public static float Bar(Vector2 spot, Vector2 from, Vector2 toward, float halfWidth)
        {
            var span = toward - from;
            var share = Mathf.Clamp01(Vector2.Dot(spot - from, span) / span.sqrMagnitude);
            return halfWidth - (spot - from - (span * share)).magnitude;
        }

        public static float Triangle(Vector2 spot, Vector2 first, Vector2 second, Vector2 third)
        {
            var sides = Mathf.Min(LeftOf(spot, first, second), LeftOf(spot, second, third));
            return Mathf.Min(sides, LeftOf(spot, third, first));
        }

        private static float LeftOf(Vector2 spot, Vector2 from, Vector2 toward)
        {
            var edge = (toward - from).normalized;
            var offset = spot - from;
            return (edge.x * offset.y) - (edge.y * offset.x);
        }
    }
}
