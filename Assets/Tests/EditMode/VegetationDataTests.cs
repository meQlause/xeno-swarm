using System.IO;
using ALS.Atmosphere;
using NUnit.Framework;
using UnityEngine;

namespace ALS.Tests.EditMode
{
    public class VegetationDataTests
    {
        [Test]
        public void HeaderBuildsTheGrid()
        {
            var data = new VegetationData(BuildBytes());
            Assert.AreEqual(1, data.PieceCount);
            Assert.AreEqual(2, data.Grid.Width);
            Assert.AreEqual(10f, data.Grid.CellSize);
            Assert.AreEqual(1f, data.CellMinY(1));
            Assert.AreEqual(4f, data.CellMaxY(1));
        }

        [Test]
        public void RangeCoversTheInstancesOfOneCell()
        {
            var data = new VegetationData(BuildBytes());
            data.GetRange(0, 0, out _, out var emptyCount);
            Assert.AreEqual(0, emptyCount);
            data.GetRange(0, 1, out var first, out var count);
            Assert.AreEqual(0, first);
            Assert.AreEqual(1, count);
        }

        [Test]
        public void InstanceMatrixDecodesPositionYawAndScale()
        {
            var data = new VegetationData(BuildBytes());
            var matrix = data.InstanceMatrix(0, 0, Matrix4x4.identity);
            Assert.AreEqual(new Vector3(-5f, 2f, -3f), matrix.GetPosition());
            Assert.AreEqual(90f, matrix.rotation.eulerAngles.y, 0.01f);
            Assert.AreEqual(2f, matrix.lossyScale.x, 0.001f);
        }

        private static byte[] BuildBytes()
        {
            using var stream = new MemoryStream();
            using var writer = new BinaryWriter(stream);
            writer.Write(1);
            writer.Write(2);
            writer.Write(1);
            writer.Write(-20f);
            writer.Write(-10f);
            writer.Write(10f);
            writer.Write(0f);
            writer.Write(1f);
            writer.Write(0f);
            writer.Write(4f);
            writer.Write(0);
            writer.Write(0);
            writer.Write(1);
            writer.Write(-5f);
            writer.Write(2f);
            writer.Write(-3f);
            writer.Write((ushort)16384);
            writer.Write((sbyte)0);
            writer.Write((sbyte)0);
            writer.Write((ushort)2000);
            writer.Write((ushort)1000);
            writer.Write((ushort)1000);
            return stream.ToArray();
        }
    }
}
