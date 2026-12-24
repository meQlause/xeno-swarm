using UnityEngine;

namespace ALS.UI
{
    internal static class Relief
    {
        private const float DiagonalShare = 0.7071f;

        private static readonly Vector2 _towardLight = new Vector2(-0.5f, 0.866f);

        public static float OctagonInside(Vector2 spot, float reach)
        {
            var side = new Vector2(Mathf.Abs(spot.x), Mathf.Abs(spot.y));
            return reach - Mathf.Max(Mathf.Max(side.x, side.y), (side.x + side.y) * DiagonalShare);
        }

        public static Vector2 OctagonOutward(Vector2 spot)
        {
            var side = new Vector2(Mathf.Abs(spot.x), Mathf.Abs(spot.y));
            var sign = new Vector2(Mathf.Sign(spot.x), Mathf.Sign(spot.y));
            if ((side.x + side.y) * DiagonalShare > Mathf.Max(side.x, side.y))
            {
                return sign * DiagonalShare;
            }

            return side.x > side.y ? new Vector2(sign.x, 0f) : new Vector2(0f, sign.y);
        }

        public static float Facing(Vector2 outward) => Vector2.Dot(outward, _towardLight);

        public static Color Lit(Color face, Vector2 outward, float strength)
        {
            var light = Facing(outward) * strength;
            var lit = Color.Lerp(face, light > 0f ? Color.white : Color.black, Mathf.Abs(light));
            lit.a = face.a;
            return lit;
        }

        public static Color Over(Color below, Color above, float cover)
        {
            var share = Mathf.Clamp01(cover) * above.a;
            var alpha = share + (below.a * (1f - share));
            if (alpha <= 0f)
            {
                return Color.clear;
            }

            var mixed = Color.Lerp(below, above, share / alpha);
            mixed.a = alpha;
            return mixed;
        }
    }
}
