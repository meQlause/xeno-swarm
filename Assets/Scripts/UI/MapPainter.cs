using ALS.Core;
using UnityEngine;

namespace ALS.UI
{
    internal sealed class MapPainter
    {
        private const int Resolution = 768;
        private const int CliffHeight = 16;
        private const int StrataHeight = 5;
        private const int GridStep = 64;
        private const int RimWidth = 3;
        private const int RockShadow = 3;

        private static readonly Color32 _deep = new Color32(4, 10, 15, 60);
        private static readonly Color32 _gridLine = new Color32(62, 200, 220, 34);
        private static readonly Color32 _ground = new Color32(66, 142, 150, 215);
        private static readonly Color32 _groundFar = new Color32(48, 108, 122, 215);
        private static readonly Color32 _litRim = new Color32(176, 240, 242, 255);
        private static readonly Color32 _shadow = new Color32(26, 62, 72, 230);
        private static readonly Color32 _rockLit = new Color32(120, 176, 182, 255);
        private static readonly Color32 _rock = new Color32(40, 62, 74, 255);
        private static readonly Color32 _cliffTop = new Color32(38, 84, 98, 245);
        private static readonly Color32 _cliffBand = new Color32(26, 60, 72, 245);
        private static readonly Color32 _cliffFoot = new Color32(5, 13, 18, 205);

        private readonly bool[] _isGround;
        private readonly bool[] _isSea;

        private MapPainter(MapGrid grid, MapFrame frame)
        {
            _isGround = Sample(grid, frame);
            _isSea = MapSea.Flood(_isGround, Resolution);
        }

        public static Texture2D Paint(MapGrid grid, MapFrame frame)
        {
            var texture = new Texture2D(Resolution, Resolution, TextureFormat.RGBA32, false);
            texture.wrapMode = TextureWrapMode.Clamp;
            texture.SetPixels32(new MapPainter(grid, frame).Shade());
            texture.Apply(false);
            return texture;
        }

        private static int IndexOf(int column, int row) =>
            (Mathf.Clamp(row, 0, Resolution - 1) * Resolution) + Mathf.Clamp(column, 0, Resolution - 1);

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

        private static Color32 SeaColor(int column, int row, int drop)
        {
            if (drop > CliffHeight)
            {
                return column % GridStep == 0 || row % GridStep == 0 ? _gridLine : _deep;
            }

            var band = (drop / StrataHeight) % 2 == 0 ? _cliffTop : _cliffBand;
            return Color.Lerp(band, _cliffFoot, (float)drop / CliffHeight);
        }

        private Color32[] Shade()
        {
            var pixels = new Color32[Resolution * Resolution];
            for (var column = 0; column < Resolution; column++)
            {
                var drop = CliffHeight;
                for (var row = Resolution - 1; row >= 0; row--)
                {
                    var index = (row * Resolution) + column;
                    drop = _isSea[index] ? drop + 1 : 0;
                    pixels[index] = _isSea[index] ? SeaColor(column, row, drop) : LandColor(column, row);
                }
            }

            return pixels;
        }

        private Color32 LandColor(int column, int row)
        {
            if (!IsGround(column, row))
            {
                return IsGround(column - 1, row + 1) || IsGround(column, row + 1) ? _rockLit : _rock;
            }

            if (IsSea(column, row + RimWidth) || IsSea(column - RimWidth, row) || IsSea(column + 1, row))
            {
                return _litRim;
            }

            var isShaded = !IsGround(column - RockShadow, row + RockShadow);
            return isShaded ? _shadow : Color.Lerp(_ground, _groundFar, (float)row / Resolution);
        }

        private bool IsGround(int column, int row) => _isGround[IndexOf(column, row)];

        private bool IsSea(int column, int row) => _isSea[IndexOf(column, row)];
    }
}
