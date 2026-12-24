using UnityEngine;

namespace ALS.UI
{
    public sealed class ReloadDialSprites
    {
        private const float GapDegrees = 76f;
        private const float FullTurn = 360f;
        private const int RingResolution = 256;
        private const int ChipWidth = 192;
        private const int ChipHeight = 96;
        private const int DotSize = 48;
        private const float RingMiddle = 0.86f;
        private const float ArcHalfWidth = 0.06f;
        private const float BackHalfWidth = 0.12f;
        private const int SegmentCount = 20;
        private const float SegmentGapShare = 0.2f;
        private const float PixelsPerUnit = 100f;

        private readonly Texture2D[] _textures;

        private ReloadDialSprites(params Texture2D[] textures)
        {
            _textures = textures;
            Back = ToSprite(textures[0]);
            Arc = ToSprite(textures[1]);
            Chip = ToSprite(textures[2]);
            Dot = ToSprite(textures[3]);
        }

        public Sprite Back { get; }

        public Sprite Arc { get; }

        public Sprite Chip { get; }

        public Sprite Dot { get; }

        public static ReloadDialSprites Create() =>
            new ReloadDialSprites(
                PaintRing(BackHalfWidth, 0f),
                PaintRing(ArcHalfWidth, SegmentGapShare),
                PaintCapsule(ChipWidth, ChipHeight),
                PaintCapsule(DotSize, DotSize)
            );

        public static Vector2 PointOnArc(float fill, float dialSize)
        {
            var radians = ArcDegrees(fill) * Mathf.Deg2Rad;
            var radius = RingMiddle * dialSize * 0.5f;
            return new Vector2(-Mathf.Sin(radians), -Mathf.Cos(radians)) * radius;
        }

        public static float ArcFill(float fill) => ArcDegrees(fill) / FullTurn;

        public void Release()
        {
            RadarSprites.DestroyAsset(Back);
            RadarSprites.DestroyAsset(Arc);
            RadarSprites.DestroyAsset(Chip);
            RadarSprites.DestroyAsset(Dot);
            foreach (var texture in _textures)
            {
                RadarSprites.DestroyAsset(texture);
            }
        }

        private static float ArcDegrees(float fill) =>
            Mathf.Lerp(GapDegrees * 0.5f, FullTurn - (GapDegrees * 0.5f), fill);

        private static Texture2D PaintRing(float halfWidth, float segmentGapShare)
        {
            var pixels = new Color32[RingResolution * RingResolution];
            var half = (RingResolution - 1) * 0.5f;
            for (var index = 0; index < pixels.Length; index++)
            {
                var offset = new Vector2((index % RingResolution) - half, (index / RingResolution) - half);
                var edge = (halfWidth * half) - Mathf.Abs(offset.magnitude - (RingMiddle * half));
                var side = Mathf.Min(edge, SegmentEdge(offset, segmentGapShare));
                pixels[index] = White(side + 0.5f);
            }

            return ToTexture(pixels, RingResolution);
        }

        private static float SegmentEdge(Vector2 offset, float gapShare)
        {
            var fromBottom = new Vector2(-offset.y, -offset.x);
            var degrees = Mathf.Repeat(Mathf.Atan2(fromBottom.y, fromBottom.x) * Mathf.Rad2Deg, FullTurn);
            var arc = degrees - (GapDegrees * 0.5f);
            var span = FullTurn - GapDegrees;
            var pixelsPerDegree = offset.magnitude * Mathf.Deg2Rad;
            var ends = Mathf.Min(arc, span - arc);
            if (gapShare <= 0f || ends < 0f)
            {
                return ends * pixelsPerDegree;
            }

            var segment = span / SegmentCount;
            var fromMiddle = Mathf.Abs(Mathf.Repeat(arc, segment) - (segment * 0.5f));
            return ((segment * (1f - gapShare) * 0.5f) - fromMiddle) * pixelsPerDegree;
        }

        private static Texture2D PaintCapsule(int width, int height)
        {
            var pixels = new Color32[width * height];
            var radius = (height - 1) * 0.5f;
            var middle = (width - 1) * 0.5f;
            for (var index = 0; index < pixels.Length; index++)
            {
                var sideways = Mathf.Abs((index % width) - middle);
                var offset = new Vector2(Mathf.Max(0f, sideways - middle + radius), (index / width) - radius);
                pixels[index] = White(radius - offset.magnitude);
            }

            return ToTexture(pixels, width);
        }

        private static Color32 White(float alpha) => new Color(1f, 1f, 1f, Mathf.Clamp01(alpha));

        private static Texture2D ToTexture(Color32[] pixels, int width)
        {
            var texture = new Texture2D(width, pixels.Length / width, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Bilinear,
                wrapMode = TextureWrapMode.Clamp,
            };
            texture.SetPixels32(pixels);
            texture.Apply(false, true);
            return texture;
        }

        private static Sprite ToSprite(Texture2D texture) =>
            Sprite.Create(
                texture,
                new Rect(0f, 0f, texture.width, texture.height),
                new Vector2(0.5f, 0.5f),
                PixelsPerUnit,
                0,
                SpriteMeshType.FullRect
            );
    }
}
