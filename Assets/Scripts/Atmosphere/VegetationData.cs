using System;
using UnityEngine;

namespace ALS.Atmosphere
{
    public sealed class VegetationData
    {
        private const int IntBytes = 4;
        private const int HeaderBytes = 24;
        private const int RecordBytes = 22;
        private const float YawStep = 360f / 65536f;
        private const float ScaleStep = 0.001f;

        private readonly byte[] _bytes;
        private readonly int[] _cellStartOffsets;
        private readonly int[] _recordOffsets;
        private readonly int _minYOffset;
        private readonly int _maxYOffset;

        public VegetationData(byte[] bytes)
        {
            _bytes = bytes;
            PieceCount = BitConverter.ToInt32(bytes, 0);
            var origin = new Vector2(BitConverter.ToSingle(bytes, 12), BitConverter.ToSingle(bytes, 16));
            Grid = new VegetationGrid(
                origin,
                BitConverter.ToSingle(bytes, 20),
                BitConverter.ToInt32(bytes, IntBytes),
                BitConverter.ToInt32(bytes, 8)
            );
            _minYOffset = HeaderBytes;
            _maxYOffset = _minYOffset + (Grid.CellCount * IntBytes);
            _cellStartOffsets = new int[PieceCount];
            _recordOffsets = new int[PieceCount];
            IndexPieces(_maxYOffset + (Grid.CellCount * IntBytes));
        }

        public VegetationGrid Grid { get; }

        public int PieceCount { get; }

        public float CellMinY(int cell)
        {
            return BitConverter.ToSingle(_bytes, _minYOffset + (cell * IntBytes));
        }

        public float CellMaxY(int cell)
        {
            return BitConverter.ToSingle(_bytes, _maxYOffset + (cell * IntBytes));
        }

        public void GetRange(int piece, int cell, out int first, out int count)
        {
            var offset = _cellStartOffsets[piece] + (cell * IntBytes);
            first = BitConverter.ToInt32(_bytes, offset);
            count = BitConverter.ToInt32(_bytes, offset + IntBytes) - first;
        }

        public Matrix4x4 InstanceMatrix(int piece, int index, Matrix4x4 meshOffset)
        {
            var offset = _recordOffsets[piece] + (index * RecordBytes);
            var position = new Vector3(
                BitConverter.ToSingle(_bytes, offset),
                BitConverter.ToSingle(_bytes, offset + 4),
                BitConverter.ToSingle(_bytes, offset + 8)
            );
            var rotation = Quaternion.Euler(
                (sbyte)_bytes[offset + 14],
                BitConverter.ToUInt16(_bytes, offset + 12) * YawStep,
                (sbyte)_bytes[offset + 15]
            );
            var scale = new Vector3(
                BitConverter.ToUInt16(_bytes, offset + 16) * ScaleStep,
                BitConverter.ToUInt16(_bytes, offset + 18) * ScaleStep,
                BitConverter.ToUInt16(_bytes, offset + 20) * ScaleStep
            );
            return Matrix4x4.TRS(position, rotation, scale) * meshOffset;
        }

        private void IndexPieces(int firstPieceOffset)
        {
            var offset = firstPieceOffset;
            for (var piece = 0; piece < PieceCount; piece++)
            {
                _cellStartOffsets[piece] = offset;
                _recordOffsets[piece] = offset + ((Grid.CellCount + 1) * IntBytes);
                var total = BitConverter.ToInt32(_bytes, offset + (Grid.CellCount * IntBytes));
                offset = _recordOffsets[piece] + (total * RecordBytes);
            }
        }
    }
}
