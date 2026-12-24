using UnityEngine;

namespace ALS.UI
{
    internal static class MapGlyphs
    {
        public static float Inside(MapIconKind kind, Vector2 spot) =>
            kind switch
            {
                MapIconKind.Goal => Goal(spot),
                MapIconKind.Workbench => Wrench(spot),
                MapIconKind.Exit => Flag(spot),
                MapIconKind.Boss => Skull(spot),
                MapIconKind.Supply => Crate(spot),
                _ => Person(spot),
            };

        private static float Goal(Vector2 spot)
        {
            var ring = 0.1f - Mathf.Abs(spot.magnitude - 0.46f);
            return Mathf.Max(ring, 0.2f - spot.magnitude);
        }

        private static float Wrench(Vector2 spot)
        {
            var turned = new Vector2(spot.x + spot.y, spot.y - spot.x) * 0.7071f;
            var shaft = Shapes.Box(turned, new Vector2(0f, -0.2f), new Vector2(0.13f, 0.4f));
            var head = Shapes.Disc(turned, new Vector2(0f, 0.3f), 0.32f);
            var slot = Shapes.Box(turned, new Vector2(0f, 0.5f), new Vector2(0.12f, 0.26f));
            return Mathf.Min(Mathf.Max(shaft, head), -slot);
        }

        private static float Flag(Vector2 spot)
        {
            var pole = Shapes.Box(spot, new Vector2(-0.3f, 0f), new Vector2(0.08f, 0.56f));
            var slope = 0.3f - Mathf.Abs(spot.y - 0.24f) - ((spot.x + 0.24f) * 0.42f);
            return Mathf.Max(pole, Mathf.Min(slope, spot.x + 0.3f));
        }

        private static float Skull(Vector2 spot)
        {
            var side = new Vector2(Mathf.Abs(spot.x), spot.y);
            var jaw = Shapes.Box(side, new Vector2(0f, -0.36f), new Vector2(0.26f, 0.2f));
            var bone = Mathf.Max(Shapes.Disc(side, new Vector2(0f, 0.12f), 0.46f), jaw);
            return Mathf.Min(bone, -Shapes.Disc(side, new Vector2(0.19f, 0.08f), 0.14f));
        }

        private static float Crate(Vector2 spot)
        {
            var body = Shapes.Box(spot, Vector2.zero, new Vector2(0.48f, 0.42f));
            var lid = Shapes.Box(spot, new Vector2(0f, 0.12f), new Vector2(0.5f, 0.045f));
            var clasp = Shapes.Box(spot, new Vector2(0f, 0f), new Vector2(0.09f, 0.12f));
            return Mathf.Min(body, Mathf.Max(-lid, clasp));
        }

        private static float Person(Vector2 spot)
        {
            var body = Mathf.Min(Shapes.Disc(spot, new Vector2(0f, -0.5f), 0.46f), spot.y + 0.5f);
            return Mathf.Max(Shapes.Disc(spot, new Vector2(0f, 0.26f), 0.25f), body);
        }
    }
}
