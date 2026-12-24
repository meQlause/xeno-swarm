using System;
using UnityEngine;

namespace ALS.UI
{
    public sealed class MapIcons
    {
        private const int Resolution = 128;
        private const float Reach = 0.8f;
        private const float RimWidth = 0.15f;
        private const float GlyphScale = 1.42f;
        private const float GlyphStep = 0.02f;

        private static readonly Color _ink = new Color32(10, 16, 22, 255);
        private static readonly Color _metal = new Color32(58, 76, 88, 255);

        private static readonly Color[] _colors =
        {
            new Color32(255, 190, 32, 255),
            new Color32(186, 126, 255, 255),
            new Color32(76, 232, 108, 255),
            new Color32(255, 70, 54, 255),
            new Color32(255, 190, 32, 255),
            new Color32(76, 232, 108, 255),
        };

        private readonly Sprite[] _sprites = new Sprite[Enum.GetValues(typeof(MapIconKind)).Length];

        public static Color ColorOf(MapIconKind kind) => _colors[(int)kind];

        public Sprite SpriteOf(MapIconKind kind)
        {
            var index = (int)kind;
            if (_sprites[index] == null)
            {
                _sprites[index] = SpritePainter.PaintUnit(Resolution, spot => Shade(kind, spot));
            }

            return _sprites[index];
        }

        public void Release()
        {
            foreach (var sprite in _sprites)
            {
                SpritePainter.Release(sprite);
            }
        }

        private static float Cover(float inside) => Mathf.Clamp01((inside * Resolution * 0.5f) + 0.5f);

        private static float GlyphCover(MapIconKind kind, Vector2 spot) =>
            Cover(MapGlyphs.Inside(kind, spot * GlyphScale) / GlyphScale);

        private static Color Shade(MapIconKind kind, Vector2 spot)
        {
            var drop = Mathf.Clamp01((1f - (spot + new Vector2(-0.05f, 0.16f)).magnitude) / 0.3f);
            var outward = spot.normalized;
            var body = Reach - spot.magnitude;
            var rim = Relief.Lit(_metal, outward, 0.7f);
            var face = Relief.Lit(ColorOf(kind), spot / Reach, 0.5f);
            var gloss = Mathf.Clamp01(1f - ((spot - new Vector2(-0.16f, 0.36f)).magnitude / 0.42f));
            face = Color.Lerp(face, Color.white, gloss * gloss * 0.55f);
            var disc = Relief.Over(rim, face, Cover(body - RimWidth));
            var lip = spot + new Vector2(-GlyphStep, GlyphStep * 2f);
            disc = Relief.Over(disc, new Color(1f, 1f, 1f, 0.45f), GlyphCover(kind, lip));
            disc = Relief.Over(disc, _ink, GlyphCover(kind, spot));
            return Relief.Over(new Color(0f, 0f, 0f, drop * 0.7f), disc, Cover(body));
        }
    }
}
