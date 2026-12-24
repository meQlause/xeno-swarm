using System;
using UnityEngine;

namespace ALS.UI
{
    internal static class SpritePainter
    {
        private const float PixelsPerUnit = 100f;

        public static Sprite Paint(Vector2Int size, Func<Vector2, Color> shade)
        {
            var pixels = new Color32[size.x * size.y];
            var middle = (Vector2)(size - Vector2Int.one) * 0.5f;
            for (var index = 0; index < pixels.Length; index++)
            {
                pixels[index] = shade(new Vector2(index % size.x, index / size.x) - middle);
            }

            var texture = new Texture2D(size.x, size.y, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Bilinear,
                wrapMode = TextureWrapMode.Clamp,
            };
            texture.SetPixels32(pixels);
            texture.Apply(false, true);
            var area = new Rect(0f, 0f, size.x, size.y);
            return Sprite.Create(texture, area, Vector2.one * 0.5f, PixelsPerUnit, 0, SpriteMeshType.FullRect);
        }

        public static Sprite PaintUnit(int side, Func<Vector2, Color> shade)
        {
            var half = (side - 1) * 0.5f;
            return Paint(new Vector2Int(side, side), spot => shade(spot / half));
        }

        public static Color White(float inside) => new Color(1f, 1f, 1f, Mathf.Clamp01(inside + 0.5f));

        public static void Release(Sprite sprite)
        {
            if (sprite == null)
            {
                return;
            }

            RadarSprites.DestroyAsset(sprite.texture);
            RadarSprites.DestroyAsset(sprite);
        }
    }
}
