using UnityEngine;

namespace ALS.UI
{
    public sealed class RadarSprites
    {
        private const int CircleResolution = 64;
        private const int RingResolution = 128;
        private const int ArrowResolution = 32;
        private const float RingWidth = 2.5f;
        private const float InnerRingScale = 0.5f;
        private const float InnerRingWidth = 1.2f;
        private const float InnerRingAlpha = 0.28f;
        private const float ArrowTipY = 0.82f;
        private const float ArrowWingX = 0.62f;
        private const float ArrowHeight = 1.5f;
        private const float ArrowNotchY = -0.32f;
        private const float ArrowNotchSlope = 0.36f;

        private readonly Texture2D[] _textures;
        private readonly Sprite[] _sprites;

        private RadarSprites(Texture2D[] textures, Sprite[] sprites)
        {
            _textures = textures;
            _sprites = sprites;
        }

        public Sprite Circle => _sprites[0];

        public Sprite Ring => _sprites[1];

        public Sprite Arrow => _sprites[2];

        public Sprite OuterRing => _sprites[3];

        public static RadarSprites Create()
        {
            var circleTex = CreateCircleTexture(CircleResolution);
            var ringTex = CreateRingTexture(RingResolution, InnerRingAlpha);
            var arrowTex = CreateArrowTexture(ArrowResolution);
            var outerTex = CreateRingTexture(RingResolution, 0f);
            var textures = new[] { circleTex, ringTex, arrowTex, outerTex };
            var sprites = new[] { ToSprite(circleTex), ToSprite(ringTex), ToSprite(arrowTex), ToSprite(outerTex) };
            return new RadarSprites(textures, sprites);
        }

        public void Dispose()
        {
            foreach (var sprite in _sprites)
            {
                DestroyAsset(sprite);
            }

            foreach (var texture in _textures)
            {
                DestroyAsset(texture);
            }
        }

        private static void DestroyAsset(Object asset)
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

        private static Sprite ToSprite(Texture2D texture)
        {
            return Sprite.Create(texture, new Rect(0f, 0f, texture.width, texture.height), new Vector2(0.5f, 0.5f));
        }

        private static Texture2D CreateCircleTexture(int size)
        {
            var texture = NewTexture(size);
            var half = (size - 1) * 0.5f;
            var radius = half - 1f;
            for (var row = 0; row < size; row++)
            {
                for (var col = 0; col < size; col++)
                {
                    var dist = Distance(col, row, half);
                    var alpha = Mathf.Clamp01(radius - dist + 0.5f);
                    texture.SetPixel(col, row, new Color(1f, 1f, 1f, alpha));
                }
            }

            texture.Apply();
            return texture;
        }

        private static Texture2D CreateRingTexture(int size, float innerAlpha)
        {
            var texture = NewTexture(size);
            var half = (size - 1) * 0.5f;
            var outerRadius = half - 1.5f;
            var innerRadius = outerRadius * InnerRingScale;
            for (var row = 0; row < size; row++)
            {
                for (var col = 0; col < size; col++)
                {
                    var dist = Distance(col, row, half);
                    var outer = Mathf.Clamp01(1f - (Mathf.Abs(dist - outerRadius) / RingWidth));
                    var inner = Mathf.Clamp01(1f - (Mathf.Abs(dist - innerRadius) / InnerRingWidth)) * innerAlpha;
                    texture.SetPixel(col, row, new Color(1f, 1f, 1f, Mathf.Max(outer, inner)));
                }
            }

            texture.Apply();
            return texture;
        }

        private static Texture2D CreateArrowTexture(int size)
        {
            var texture = NewTexture(size);
            var half = (size - 1) * 0.5f;
            for (var row = 0; row < size; row++)
            {
                var normY = (row - half) / half;
                for (var col = 0; col < size; col++)
                {
                    var absX = Mathf.Abs((col - half) / half);
                    var topWidth = ArrowWingX * (ArrowTipY - normY) / ArrowHeight;
                    var notchY = ArrowNotchY - (ArrowNotchSlope * absX / ArrowWingX);
                    var edge = Mathf.Min(Mathf.Min(topWidth - absX, normY - notchY), ArrowTipY - normY);
                    var alpha = Mathf.Clamp01((edge * half) + 0.5f);
                    texture.SetPixel(col, row, new Color(1f, 1f, 1f, alpha));
                }
            }

            texture.Apply();
            return texture;
        }

        private static Texture2D NewTexture(int size)
        {
            return new Texture2D(size, size, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Bilinear,
                wrapMode = TextureWrapMode.Clamp,
            };
        }

        private static float Distance(int col, int row, float half)
        {
            var deltaX = col - half;
            var deltaY = row - half;
            return Mathf.Sqrt((deltaX * deltaX) + (deltaY * deltaY));
        }
    }
}
