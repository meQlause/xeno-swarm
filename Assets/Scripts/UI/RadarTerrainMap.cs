using System;
using UnityEngine;

namespace ALS.UI
{
    public sealed class RadarTerrainMap
    {
        public const int Resolution = 96;

        private const float DiscRadius = ((Resolution - 1) * 0.5f) - 0.5f;
        private const float MaskShare = 0.93f;
        private const float EdgeSoftness = 5f;
        private const float SampleMargin = 3f;
        private const float HalfIndex = (Resolution - 1) * 0.5f;
        private const float MoveThresholdSq = 2.25f;
        private const float YawThresholdDegrees = 2.0f;

        private static readonly Color32 _groundColor = new Color32(70, 170, 178, 84);
        private static readonly Color32 _shadowColor = new Color32(6, 26, 32, 130);
        private static readonly Color32 _softShadowColor = new Color32(30, 90, 98, 104);
        private static readonly Color32 _litEdgeColor = new Color32(168, 244, 248, 235);
        private static readonly Color32 _cliffColor = new Color32(10, 20, 27, 190);
        private static readonly Color32 _wallColor = new Color32(4, 9, 13, 205);
        private static readonly Color32 _outsideColor = new Color32(0, 0, 0, 0);

        private readonly Color32[] _pixels = new Color32[Resolution * Resolution];
        private readonly bool[] _walkable = new bool[Resolution * Resolution];
        private readonly bool[] _inDisc = new bool[Resolution * Resolution];
        private Func<Vector3, bool> _isWalkable;
        private Vector3 _lastCenter;
        private float _lastYaw;
        private bool _hasBaked;

        public Color32[] Pixels => _pixels;

        public bool HasSource => _isWalkable != null;

        public Vector3 BakedCenter => _lastCenter;

        public static Texture2D CreateTexture()
        {
            return new Texture2D(Resolution, Resolution, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Bilinear,
                wrapMode = TextureWrapMode.Clamp,
            };
        }

        public void SetSource(Func<Vector3, bool> isWalkable)
        {
            _isWalkable = isWalkable;
            _hasBaked = false;
        }

        public void TryBakeTo(Texture2D texture, RadarLens lens)
        {
            if (_isWalkable == null || !NeedsBake(lens.Center, lens.CameraYaw))
            {
                return;
            }

            _hasBaked = true;
            _lastCenter = lens.Center;
            _lastYaw = lens.CameraYaw;
            Bake(lens, _isWalkable);
            ApplyTo(texture);
        }

        public void Bake(RadarLens lens, Func<Vector3, bool> isWalkable)
        {
            var radians = lens.CameraYaw * Mathf.Deg2Rad;
            var basis = new SampleBasis(lens.Center, lens.Range, Mathf.Cos(radians), Mathf.Sin(radians));
            SampleGrid(basis, isWalkable);
            ShadeGrid();
        }

        public void ApplyTo(Texture2D texture)
        {
            texture.SetPixels32(_pixels);
            texture.Apply(false);
        }

        private static float EdgeInside(int col, int row) =>
            Relief.OctagonInside(new Vector2(col - HalfIndex, row - HalfIndex), DiscRadius * MaskShare);

        private static Color32 WithEdgeAlpha(Color32 color, float inside)
        {
            var alpha = (byte)Mathf.RoundToInt(color.a * Mathf.Clamp01(inside / EdgeSoftness));
            return new Color32(color.r, color.g, color.b, alpha);
        }

        private static bool SamplePoint(int col, int row, SampleBasis basis, Func<Vector3, bool> isWalkable)
        {
            if (isWalkable == null)
            {
                return false;
            }

            var right = ((col - HalfIndex) / DiscRadius) * basis.Range;
            var forward = ((row - HalfIndex) / DiscRadius) * basis.Range;
            var worldX = basis.Center.x + (right * basis.Cos) + (forward * basis.Sin);
            var worldZ = basis.Center.z - (right * basis.Sin) + (forward * basis.Cos);
            return isWalkable(new Vector3(worldX, basis.Center.y, worldZ));
        }

        private bool NeedsBake(Vector3 center, float cameraYaw)
        {
            if (!_hasBaked)
            {
                return true;
            }

            var deltaX = center.x - _lastCenter.x;
            var deltaZ = center.z - _lastCenter.z;
            var movedSq = (deltaX * deltaX) + (deltaZ * deltaZ);
            return movedSq > MoveThresholdSq || Mathf.Abs(Mathf.DeltaAngle(cameraYaw, _lastYaw)) > YawThresholdDegrees;
        }

        private void SampleGrid(SampleBasis basis, Func<Vector3, bool> isWalkable)
        {
            for (var row = 0; row < Resolution; row++)
            {
                for (var col = 0; col < Resolution; col++)
                {
                    var index = (row * Resolution) + col;
                    var inside = EdgeInside(col, row) > -SampleMargin;
                    _inDisc[index] = inside;
                    _walkable[index] = inside && SamplePoint(col, row, basis, isWalkable);
                }
            }
        }

        private void ShadeGrid()
        {
            for (var row = 0; row < Resolution; row++)
            {
                for (var col = 0; col < Resolution; col++)
                {
                    var index = (row * Resolution) + col;
                    _pixels[index] = ShadePixel(col, row, index);
                }
            }
        }

        private Color32 ShadePixel(int col, int row, int index)
        {
            if (!_inDisc[index])
            {
                return _outsideColor;
            }

            var color = _walkable[index] ? GroundColor(col, row) : RockColor(col, row);
            return WithEdgeAlpha(color, EdgeInside(col, row));
        }

        private Color32 GroundColor(int col, int row)
        {
            if (IsRock(col - 1, row + 1))
            {
                return _shadowColor;
            }

            return IsRock(col - 2, row + 2) ? _softShadowColor : _groundColor;
        }

        private Color32 RockColor(int col, int row)
        {
            if (!IsRock(col - 1, row + 1))
            {
                return _litEdgeColor;
            }

            return IsRock(col + 1, row - 1) ? _cliffColor : _wallColor;
        }

        private bool IsRock(int col, int row)
        {
            var clampedCol = Mathf.Clamp(col, 0, Resolution - 1);
            var clampedRow = Mathf.Clamp(row, 0, Resolution - 1);
            var index = (clampedRow * Resolution) + clampedCol;
            return !_inDisc[index] || !_walkable[index];
        }

        private readonly struct SampleBasis
        {
            public SampleBasis(Vector3 center, float range, float cos, float sin)
            {
                Center = center;
                Range = range;
                Cos = cos;
                Sin = sin;
            }

            public Vector3 Center { get; }
            public float Range { get; }
            public float Cos { get; }
            public float Sin { get; }
        }
    }
}
