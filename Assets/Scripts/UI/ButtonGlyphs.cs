using UnityEngine;

namespace ALS.UI
{
    internal static class ButtonGlyphs
    {
        public static float Inside(ButtonGlyph kind, Vector2 spot) =>
            kind switch
            {
                ButtonGlyph.Roll => Roll(spot),
                ButtonGlyph.Melee => Blade(spot),
                ButtonGlyph.Grenade => Grenade(spot),
                ButtonGlyph.Pause => Pause(spot),
                ButtonGlyph.Medkit => Cross(spot),
                ButtonGlyph.Jump => Jump(spot),
                ButtonGlyph.Close => Close(spot),
                _ => -1f,
            };

        private static float Roll(Vector2 spot)
        {
            var ring = 0.13f - Mathf.Abs(spot.magnitude - 0.52f);
            var gap = Shapes.Triangle(spot, Vector2.zero, new Vector2(1.6f, -0.1f), new Vector2(1f, 1.2f));
            var tip = Shapes.Triangle(
                spot,
                new Vector2(0.1f, 0.94f),
                new Vector2(0.1f, 0.1f),
                new Vector2(0.74f, 0.42f)
            );
            var body = Shapes.Disc(spot, new Vector2(-0.02f, -0.04f), 0.17f);
            return Mathf.Max(Mathf.Max(Mathf.Min(ring, -gap), tip), body);
        }

        private static float Blade(Vector2 spot)
        {
            var outer = Shapes.Disc(spot, new Vector2(-0.12f, -0.12f), 0.86f);
            var inner = Shapes.Disc(spot, new Vector2(-0.36f, -0.36f), 0.86f);
            var slash = Mathf.Min(outer, -inner);
            var knife = Shapes.Bar(spot, new Vector2(-0.62f, -0.62f), new Vector2(0.06f, 0.06f), 0.1f);
            var guard = Shapes.Bar(spot, new Vector2(-0.5f, -0.14f), new Vector2(-0.14f, -0.5f), 0.08f);
            return Mathf.Max(slash, Mathf.Max(knife, guard));
        }

        private static float Grenade(Vector2 spot)
        {
            var body = Shapes.Disc(spot, new Vector2(-0.06f, -0.2f), 0.5f);
            var seam = Shapes.Box(spot, new Vector2(-0.06f, -0.2f), new Vector2(0.6f, 0.045f));
            var neck = Shapes.Box(spot, new Vector2(-0.06f, 0.38f), new Vector2(0.17f, 0.12f));
            var lever = Shapes.Bar(spot, new Vector2(-0.06f, 0.56f), new Vector2(0.52f, 0.3f), 0.08f);
            var pin = 0.06f - Mathf.Abs((spot - new Vector2(-0.42f, 0.6f)).magnitude - 0.17f);
            return Mathf.Max(Mathf.Min(body, -seam), Mathf.Max(neck, Mathf.Max(lever, pin)));
        }

        private static float Pause(Vector2 spot) =>
            Shapes.Box(new Vector2(Mathf.Abs(spot.x), spot.y), new Vector2(0.32f, 0f), new Vector2(0.15f, 0.56f));

        private static float Close(Vector2 spot)
        {
            var side = new Vector2(Mathf.Abs(spot.x), Mathf.Abs(spot.y));
            return Shapes.Bar(side, Vector2.zero, new Vector2(0.48f, 0.48f), 0.14f);
        }

        private static float Cross(Vector2 spot) =>
            Mathf.Max(
                Shapes.Box(spot, Vector2.zero, new Vector2(0.62f, 0.22f)),
                Shapes.Box(spot, Vector2.zero, new Vector2(0.22f, 0.62f))
            );

        private static float Jump(Vector2 spot)
        {
            var side = new Vector2(Mathf.Abs(spot.x), spot.y);
            var upper = Shapes.Bar(side, new Vector2(0f, 0.7f), new Vector2(0.52f, 0.2f), 0.13f);
            var lower = Shapes.Bar(side, new Vector2(0f, 0.24f), new Vector2(0.52f, -0.26f), 0.13f);
            var ground = Shapes.Box(side, new Vector2(0f, -0.66f), new Vector2(0.62f, 0.09f));
            return Mathf.Max(Mathf.Max(upper, lower), ground);
        }
    }
}
