using System;
using UnityEngine;

namespace ALS.UI
{
    public sealed class RadarTerrainMap
    {
        public const int Resolution = 64;

        private const float DiscRadius = ((Resolution - 1) * 0.5f) - 0.5f;
        private const float HalfIndex = (Resolution - 1) * 0.5f;
        private const float MoveThresholdSq = 1.0f;
        private const float YawThresholdDegrees = 2.0f;

        private static readonly Color32 _walkableColor = new Color32(22, 58, 66, 155);
        private static readonly Color32 _boundaryColor = new Color32(110, 220, 235, 220);
        private static readonly Color32 _blockedColor = new Color32(6, 14, 18, 175);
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

        public void TryBakeTo(Texture2D texture, Vector3 center, float cameraYaw, float range)
        {
            if (_isWalkable == null || !NeedsBake(center, cameraYaw))
            {
                return;
            }

            _hasBaked = true;
            _lastCenter = center;
            _lastYaw = cameraYaw;
            Bake(center, cameraYaw, range, _isWalkable);
            ApplyTo(texture);
        }

        public void Bake(Vector3 center, float cameraYaw, float range, Func<Vector3, bool> isWalkable)
        {
            var radians = cameraYaw * Mathf.Deg2Rad;
            var basis = new SampleBasis(center, range, Mathf.Cos(radians), Mathf.Sin(radians));
            SampleGrid(basis, isWalkable);
            ShadeGrid();
        }

        public void ApplyTo(Texture2D texture)
        {
            texture.SetPixels32(_pixels);
            texture.Apply(false);
        }

        private static Color32 WithEdgeAlpha(Color32 color, float distancePx)
        {
            var edgeAlpha = Mathf.Clamp01(DiscRadius - distancePx + 0.5f);
            var alpha = (byte)Mathf.RoundToInt(color.a * edgeAlpha);
            return new Color32(color.r, color.g, color.b, alpha);
        }

        private static float DistanceFromCenter(int col, int row)
        {
            var deltaX = col - HalfIndex;
            var deltaY = row - HalfIndex;
            return Mathf.Sqrt((deltaX * deltaX) + (deltaY * deltaY));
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
            var maxRadius = DiscRadius + 0.5f;
            for (var row = 0; row < Resolution; row++)
            {
                for (var col = 0; col < Resolution; col++)
                {
                    var index = (row * Resolution) + col;
                    var inside = DistanceFromCenter(col, row) <= maxRadius;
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

            var openColor = HasBlockedNeighbor(col, row) ? _boundaryColor : _walkableColor;
            var baseColor = _walkable[index] ? openColor : _blockedColor;
            return WithEdgeAlpha(baseColor, DistanceFromCenter(col, row));
        }

        private bool HasBlockedNeighbor(int col, int row)
        {
            return IsBlockedInside(col - 1, row)
                || IsBlockedInside(col + 1, row)
                || IsBlockedInside(col, row - 1)
                || IsBlockedInside(col, row + 1);
        }

        private bool IsBlockedInside(int col, int row)
        {
            if (col < 0 || col >= Resolution || row < 0 || row >= Resolution)
            {
                return false;
            }

            var index = (row * Resolution) + col;
            return _inDisc[index] && !_walkable[index];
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
