using System;
using UnityEngine;

namespace ALS.Core
{
    [Serializable]
    public class MapGrid
    {
        [SerializeField]
        private Vector2 _origin;

        [SerializeField]
        private float _cell;

        [SerializeField]
        private int _width;

        [SerializeField]
        private string _bits;

        private byte[] _open;

        public static MapGrid Pack(Vector2 origin, float cell, int width, bool[] isOpen)
        {
            var packed = new byte[(isOpen.Length + 7) / 8];
            for (var index = 0; index < isOpen.Length; index++)
            {
                if (isOpen[index])
                {
                    packed[index / 8] |= (byte)(1 << (index % 8));
                }
            }

            return new MapGrid
            {
                _origin = origin,
                _cell = cell,
                _width = width,
                _bits = Convert.ToBase64String(packed),
            };
        }

        public static MapGrid FromJson(string json)
        {
            var grid = string.IsNullOrEmpty(json) ? null : JsonUtility.FromJson<MapGrid>(json);
            return grid ?? new MapGrid();
        }

        public bool Contains(Vector2 spot)
        {
            var column = Mathf.FloorToInt((spot.x - _origin.x) / _cell);
            var row = Mathf.FloorToInt((spot.y - _origin.y) / _cell);
            return column >= 0 && column < _width && row >= 0 && IsOpen((row * _width) + column);
        }

        public Rect Bounds()
        {
            var min = new Vector2Int(int.MaxValue, int.MaxValue);
            var max = Vector2Int.zero;
            for (var index = 0; index < Open().Length * 8; index++)
            {
                if (IsOpen(index))
                {
                    var spot = new Vector2Int(index % _width, index / _width);
                    min = Vector2Int.Min(min, spot);
                    max = Vector2Int.Max(max, spot + Vector2Int.one);
                }
            }

            if (min.x > max.x)
            {
                return new Rect(0f, 0f, 1f, 1f);
            }

            var low = _origin + ((Vector2)min * _cell);
            var high = _origin + ((Vector2)max * _cell);
            return Rect.MinMaxRect(low.x, low.y, high.x, high.y);
        }

        private bool IsOpen(int index)
        {
            var open = Open();
            return index / 8 < open.Length && (open[index / 8] & (1 << (index % 8))) != 0;
        }

        private byte[] Open()
        {
            _open ??= Convert.FromBase64String(_bits ?? string.Empty);
            return _open;
        }
    }
}
