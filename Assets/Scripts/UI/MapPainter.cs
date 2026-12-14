using ALS.Core;
using UnityEngine;

namespace ALS.UI
{
    internal static class MapPainter
    {
        private const int Resolution = 768;

        private static readonly Color32 _outside = new Color32(10, 18, 28, 255);
        private static readonly Color32 _ground = new Color32(46, 92, 104, 255);
        private static readonly Color32 _edge = new Color32(110, 220, 235, 255);

        public static Texture2D Paint(MapGrid grid, MapFrame frame)
        {
            var isGround = Sample(grid, frame);
            var pixels = new Color32[isGround.Length];
            for (var index = 0; index < pixels.Length; index++)
            {
                pixels[index] = Shade(isGround, index);
            }

            var texture = new Texture2D(Resolution, Resolution, TextureFormat.RGBA32, false);
            texture.wrapMode = TextureWrapMode.Clamp;
            texture.SetPixels32(pixels);
            texture.Apply(false);
            return texture;
        }

        private static Color32 Shade(bool[] isGround, int index)
        {
            if (!isGround[index])
            {
                return _outside;
            }

            return IsRim(isGround, index) ? _edge : _ground;
        }

        private static bool[] Sample(MapGrid grid, MapFrame frame)
        {
            var isGround = new bool[Resolution * Resolution];
            for (var index = 0; index < isGround.Length; index++)
            {
                var spot = new Vector2(index % Resolution, index / Resolution);
                isGround[index] = grid.Contains(frame.ToWorld((spot + (Vector2.one * 0.5f)) / Resolution));
            }

            return isGround;
        }

        private static bool IsRim(bool[] isGround, int index)
        {
            var column = index % Resolution;
            var inner = column > 0 && column < Resolution - 1;
            var row = index / Resolution;
            if (!inner || row == 0 || row == Resolution - 1)
            {
                return true;
            }

            return !isGround[index - 1]
                || !isGround[index + 1]
                || !isGround[index - Resolution]
                || !isGround[index + Resolution];
        }
    }
}
