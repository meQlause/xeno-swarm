using System;
using UnityEngine;

namespace ALS.UI
{
    public sealed class ButtonArt
    {
        public const float LineReach = 0.74f;

        private const int Resolution = 192;
        private const float LineHalfWidth = 0.024f;
        private const float InnerLineReach = 0.62f;
        private const float InnerLineHalfWidth = 0.008f;
        private const float InnerLineStrength = 0.4f;
        private const float HaloWidth = 0.15f;
        private const float HaloStrength = 0.6f;
        private const float EdgeWidth = 0.2f;
        private const float FillStrength = 0.2f;
        private const float EdgeStrength = 0.34f;
        private const float DropDistance = 0.045f;
        private const float DropWidth = 0.1f;
        private const float DropStrength = 0.5f;
        private const float GlintWidth = 0.05f;
        private const float GlintStrength = 0.55f;

        private readonly Sprite[] _glyphs = new Sprite[Enum.GetValues(typeof(ButtonGlyph)).Length];

        public ButtonArt()
        {
            Glass = SpritePainter.PaintUnit(Resolution, GlassShade);
            Line = SpritePainter.PaintUnit(Resolution, LineShade);
            Fill = SpritePainter.PaintUnit(Resolution, spot => White(Relief.OctagonInside(spot, LineReach)));
            Glow = SpritePainter.PaintUnit(Resolution, GlowShade);
        }

        public Sprite Glass { get; }

        public Sprite Line { get; }

        public Sprite Fill { get; }

        public Sprite Glow { get; }

        public Sprite GlyphOf(ButtonGlyph kind)
        {
            var index = (int)kind;
            if (_glyphs[index] == null)
            {
                _glyphs[index] = SpritePainter.PaintUnit(Resolution, spot => White(ButtonGlyphs.Inside(kind, spot)));
            }

            return _glyphs[index];
        }

        public void Release()
        {
            SpritePainter.Release(Glass);
            SpritePainter.Release(Line);
            SpritePainter.Release(Fill);
            SpritePainter.Release(Glow);
            foreach (var glyph in _glyphs)
            {
                SpritePainter.Release(glyph);
            }
        }

        private static float Cover(float inside) => Mathf.Clamp01((inside * Resolution * 0.5f) + 0.5f);

        private static Color White(float inside) => new Color(1f, 1f, 1f, Cover(inside));

        private static Color GlassShade(Vector2 spot)
        {
            var inside = Relief.OctagonInside(spot, LineReach);
            var drop = Mathf.Abs(Relief.OctagonInside(spot + (Vector2.up * DropDistance), LineReach));
            var shadow = new Color(0f, 0f, 0f, Mathf.Clamp01(1f - (drop / DropWidth)) * DropStrength);
            if (inside < 0f)
            {
                return shadow;
            }

            var edge = Mathf.Clamp01(1f - (inside / EdgeWidth));
            var fill = new Color(0.02f, 0.05f, 0.07f, FillStrength + (edge * edge * EdgeStrength));
            var facing = Relief.Facing(Relief.OctagonOutward(spot));
            var glint = Mathf.Clamp01(1f - (Mathf.Abs(inside - GlintWidth) / GlintWidth)) * Mathf.Max(0f, facing);
            return Relief.Over(Relief.Over(shadow, fill, 1f), new Color(1f, 1f, 1f, GlintStrength), glint);
        }

        private static Color LineShade(Vector2 spot)
        {
            var distance = Mathf.Abs(Relief.OctagonInside(spot, LineReach));
            var halo = Mathf.Clamp01(1f - (distance / HaloWidth));
            var inner = InnerLineHalfWidth - Mathf.Abs(Relief.OctagonInside(spot, InnerLineReach));
            var soft = Mathf.Max(halo * halo * HaloStrength, Cover(inner) * InnerLineStrength);
            return new Color(1f, 1f, 1f, Mathf.Max(Cover(LineHalfWidth - distance), soft));
        }

        private static Color GlowShade(Vector2 spot)
        {
            var distance = Mathf.Abs(Relief.OctagonInside(spot, LineReach));
            var halo = Mathf.Clamp01(1f - (distance / (1f - LineReach)));
            return new Color(1f, 1f, 1f, halo * halo);
        }
    }
}
