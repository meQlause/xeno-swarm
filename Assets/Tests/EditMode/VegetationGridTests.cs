using ALS.Atmosphere;
using NUnit.Framework;
using UnityEngine;

namespace ALS.Tests.EditMode
{
    public class VegetationGridTests
    {
        private const float CellSize = 10f;

        [Test]
        public void CellIndexFloorsNegativeCoordinates()
        {
            var grid = CreateGrid();
            Assert.AreEqual(0, grid.CellIndex(-95f, -195f));
            Assert.AreEqual(1, grid.CellIndex(-89f, -195f));
            Assert.AreEqual(grid.Width, grid.CellIndex(-95f, -189f));
        }

        [Test]
        public void CellIndexIsMinusOneOutsideTheGrid()
        {
            var grid = CreateGrid();
            Assert.AreEqual(-1, grid.CellIndex(-100.5f, -195f));
            Assert.AreEqual(-1, grid.CellIndex(-95f, -200.5f));
            Assert.AreEqual(-1, grid.CellIndex(100.5f, -195f));
        }

        [Test]
        public void CollectCellsReturnsOnlyTheCentreCellForTinyRadius()
        {
            var grid = CreateGrid();
            var result = new int[grid.CellCount];
            var count = grid.CollectCells(new Vector2(-45f, -145f), 0.1f, result);
            Assert.AreEqual(1, count);
            Assert.AreEqual(grid.CellIndex(-45f, -145f), result[0]);
        }

        [Test]
        public void CollectCellsSkipsCornerCellsOutsideTheCircle()
        {
            var grid = CreateGrid();
            var result = new int[grid.CellCount];
            var count = grid.CollectCells(new Vector2(0f, 0f), 12f, result);
            var corner = grid.CellIndex(-18f, -18f);
            for (var index = 0; index < count; index++)
            {
                Assert.AreNotEqual(corner, result[index]);
            }

            Assert.IsTrue(count > 4);
        }

        [Test]
        public void CollectCellsClampsToTheGrid()
        {
            var grid = CreateGrid();
            var result = new int[grid.CellCount];
            var count = grid.CollectCells(new Vector2(-100f, -200f), 30f, result);
            for (var index = 0; index < count; index++)
            {
                Assert.GreaterOrEqual(result[index], 0);
                Assert.Less(result[index], grid.CellCount);
            }

            Assert.AreEqual(11, count);
        }

        [Test]
        public void CollectCellsStopsAtBufferCapacity()
        {
            var grid = CreateGrid();
            var result = new int[3];
            Assert.AreEqual(3, grid.CollectCells(new Vector2(0f, 0f), 50f, result));
        }

        private static VegetationGrid CreateGrid()
        {
            return new VegetationGrid(new Vector2(-100f, -200f), CellSize, 20, 20);
        }
    }
}
