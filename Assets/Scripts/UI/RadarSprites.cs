using UnityEngine;

namespace ALS.UI
{
    public sealed class RadarSprites
    {
        private const int DialResolution = 256;
        private const int MarkerResolution = 96;
        private const float LineReach = 0.82f;
        private const float LineHalfWidth = 0.013f;
        private const float InnerLineReach = 0.755f;
        private const float InnerLineHalfWidth = 0.004f;
        private const float InnerLineStrength = 0.45f;
        private const float HaloWidth = 0.1f;
        private const float HaloStrength = 0.55f;
        private const float TickHalfWidth = 0.011f;
        private const float TickReach = 0.05f;
        private const float DropDistance = 0.03f;
        private const float DropStrength = 0.55f;
        private const float InnerShadowWidth = 0.22f;
        private const float RangeRingHalfWidth = 0.007f;
        private const float RangeRingReach = 0.41f;
        private const float ArrowOutline = 0.13f;
        private const float BeamHalfDegrees = 34f;
        private const float BeamSoftDegrees = 8f;
        private const float BeamStrength = 0.55f;
        private const float PulseReach = 0.86f;
        private const float PulseWidth = 0.12f;
        private const float PulseStrength = 0.7f;
        private const float BeadReach = 0.62f;

        private static readonly Color _glow = new Color32(62, 246, 255, 255);
        private static readonly Color _ink = new Color32(4, 9, 13, 255);

        private static readonly Vector2 _arrowTip = new Vector2(0f, 0.86f);
        private static readonly Vector2 _arrowWing = new Vector2(0.68f, -0.72f);
        private static readonly Vector2 _arrowNotch = new Vector2(0f, -0.36f);

        private RadarSprites()
        {
            Line = SpritePainter.PaintUnit(DialResolution, LineShade);
            Glass = SpritePainter.PaintUnit(DialResolution, GlassShade);
            Beam = SpritePainter.PaintUnit(DialResolution, BeamShade);
            Arrow = SpritePainter.PaintUnit(MarkerResolution, ArrowShade);
            Pulse = SpritePainter.PaintUnit(MarkerResolution, PulseShade);
            Bead = SpritePainter.PaintUnit(MarkerResolution, BeadShade);
        }

        public Sprite Line { get; }

        public Sprite Glass { get; }

        public Sprite Beam { get; }

        public Sprite Arrow { get; }

        public Sprite Bead { get; }

        public Sprite Pulse { get; }

        public static RadarSprites Create() => new RadarSprites();

        public static void DestroyAsset(Object asset)
        {
            if (asset == null)
            {
                return;
            }

            if (Application.isPlaying)
            {
                Object.Destroy(asset);
                return;
            }

            Object.DestroyImmediate(asset);
        }

        public void Release()
        {
            SpritePainter.Release(Line);
            SpritePainter.Release(Glass);
            SpritePainter.Release(Beam);
            SpritePainter.Release(Arrow);
            SpritePainter.Release(Bead);
            SpritePainter.Release(Pulse);
        }

        private static float DialCover(float inside) => Mathf.Clamp01((inside * DialResolution * 0.5f) + 0.5f);

        private static float MarkerCover(float inside) => Mathf.Clamp01((inside * MarkerResolution * 0.5f) + 0.5f);

        private static Color LineShade(Vector2 spot)
        {
            var distance = Mathf.Abs(Relief.OctagonInside(spot, LineReach));
            var drop = Mathf.Abs(Relief.OctagonInside(spot + (Vector2.up * DropDistance), LineReach));
            var shadow = new Color(0f, 0f, 0f, Mathf.Clamp01(1f - (drop / HaloWidth)) * DropStrength);
            var halo = Mathf.Clamp01(1f - (distance / HaloWidth));
            var fromAxis = Mathf.Min(Mathf.Abs(spot.x), Mathf.Abs(spot.y));
            var tick = Mathf.Min(TickReach - distance, TickHalfWidth - fromAxis);
            var inner = InnerLineHalfWidth - Mathf.Abs(Relief.OctagonInside(spot, InnerLineReach));
            var soft = Mathf.Max(halo * halo * HaloStrength, DialCover(inner) * InnerLineStrength);
            var solid = DialCover(Mathf.Max(LineHalfWidth - distance, tick));
            var bright = Mathf.Max(0f, Relief.Facing(Relief.OctagonOutward(spot))) * solid;
            return Relief.Over(shadow, Color.Lerp(_glow, Color.white, bright * 0.6f), Mathf.Max(solid, soft));
        }

        private static Color GlassShade(Vector2 spot)
        {
            var glass = Relief.OctagonInside(spot, LineReach);
            if (glass < 0f)
            {
                return Color.clear;
            }

            var ringEdge = RangeRingHalfWidth - Mathf.Abs(spot.magnitude - RangeRingReach);
            var lines = new Color(_glow.r, _glow.g, _glow.b, 0.35f * DialCover(ringEdge));
            var fade = Mathf.Clamp01(1f - (glass / InnerShadowWidth));
            return Relief.Over(lines, new Color(0f, 0f, 0f, fade * fade * 0.5f), 1f);
        }

        private static Color BeamShade(Vector2 spot)
        {
            var turn = Mathf.Abs(Mathf.Atan2(spot.x, spot.y)) * Mathf.Rad2Deg;
            var side = Mathf.Clamp01((BeamHalfDegrees - turn) / BeamSoftDegrees);
            return new Color(1f, 1f, 1f, side * Mathf.Clamp01(1f - spot.magnitude) * BeamStrength);
        }

        private static Color ArrowShade(Vector2 spot)
        {
            var point = new Vector2(Mathf.Abs(spot.x), spot.y);
            var side = EdgeInside(point, _arrowTip, _arrowWing);
            var inside = Mathf.Min(side, EdgeInside(point, _arrowWing, _arrowNotch));
            var facet = spot.x < 0f ? Color.white : new Color(0.52f, 0.52f, 0.52f, 1f);
            var color = Color.Lerp(_ink, facet, MarkerCover(inside - ArrowOutline));
            color.a = MarkerCover(inside);
            return color;
        }

        private static float EdgeInside(Vector2 point, Vector2 from, Vector2 toward)
        {
            var edge = (toward - from).normalized;
            var offset = point - from;
            return (edge.y * offset.x) - (edge.x * offset.y);
        }

        private static Color PulseShade(Vector2 spot)
        {
            var fade = Mathf.Clamp01(1f - (Mathf.Abs(spot.magnitude - PulseReach) / PulseWidth));
            return new Color(1f, 1f, 1f, fade * PulseStrength);
        }

        private static Color BeadShade(Vector2 spot)
        {
            var drop = Mathf.Clamp01((0.95f - (spot + new Vector2(-0.08f, 0.2f)).magnitude) / 0.45f);
            var shine = Mathf.Clamp01(1f - ((spot - new Vector2(-0.2f, 0.26f)).magnitude / 0.8f));
            var ball = Color.Lerp(new Color(0.45f, 0.45f, 0.45f, 1f), Color.white, shine * 1.4f);
            return Relief.Over(new Color(0f, 0f, 0f, drop * 0.75f), ball, MarkerCover(BeadReach - spot.magnitude));
        }
    }
}
