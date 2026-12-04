using ALS.Navigation;
using NUnit.Framework;
using UnityEngine;

namespace ALS.Tests.EditMode
{
    public class NavGridTests
    {
        private NavGrid _grid;

        [SetUp]
        public void CreateGrid()
        {
            _grid = new NavGrid(new Vector3(-5f, 0f, -5f), 1f, 10, 10);
        }

        [Test]
        public void CellCenterRoundTripsToSameCell()
        {
            for (var cell = 0; cell < _grid.Count; cell++)
            {
                Assert.AreEqual(cell, _grid.ToCell(_grid.CellCenter(cell)));
            }
        }

        [Test]
        public void PositionsOutsideClampToEdgeCells()
        {
            Assert.AreEqual(0, _grid.ToCell(new Vector3(-50f, 0f, -50f)));
            Assert.AreEqual(_grid.Count - 1, _grid.ToCell(new Vector3(50f, 0f, 50f)));
        }

        [Test]
        public void NearestWalkableReturnsSameCellWhenFree()
        {
            Assert.AreEqual(44, _grid.NearestWalkable(44));
        }

        [Test]
        public void NearestWalkableEscapesBlockedBlock()
        {
            Block(33, 34, 35, 43, 44, 45, 53, 54, 55);
            var found = _grid.NearestWalkable(44);
            Assert.IsFalse(_grid.IsBlocked(found));
            Assert.LessOrEqual(Mathf.Abs(_grid.CellX(found) - 4), 2);
            Assert.LessOrEqual(Mathf.Abs(_grid.CellZ(found) - 4), 2);
        }

        [Test]
        public void LineOfSightIsClearOnOpenGround()
        {
            Assert.IsTrue(_grid.HasLineOfSight(new Vector3(-4f, 0f, 0f), new Vector3(4f, 0f, 0f)));
        }

        [Test]
        public void LineOfSightStopsAtBlockedCell()
        {
            _grid.SetBlocked(_grid.ToCell(Vector3.zero), true);
            Assert.IsFalse(_grid.HasLineOfSight(new Vector3(-4f, 0f, 0.1f), new Vector3(4f, 0f, 0.1f)));
        }

        [Test]
        public void RecentreMovesTheGridToTheNewCenter()
        {
            _grid.Recentre(new Vector3(20f, 0f, 30f));
            Assert.AreEqual(new Vector3(15.5f, 0f, 25.5f), _grid.CellCenter(0));
            Assert.AreEqual(55, _grid.ToCell(new Vector3(20.2f, 0f, 30.2f)));
        }

        [Test]
        public void RecentreOnZeroRestoresTheOriginalGrid()
        {
            _grid.Recentre(new Vector3(20f, 0f, 30f));
            _grid.Recentre(Vector3.zero);
            Assert.AreEqual(new Vector3(-4.5f, 0f, -4.5f), _grid.CellCenter(0));
        }

        [Test]
        public void GroundHeightInterpolatesBetweenCellCentres()
        {
            _grid.SetGround(_grid.ToCell(new Vector3(0.5f, 0f, 0.5f)), 2f);
            _grid.SetGround(_grid.ToCell(new Vector3(1.5f, 0f, 0.5f)), 4f);
            Assert.AreEqual(3f, _grid.GroundHeight(new Vector3(1f, 0f, 0.5f)), 0.001f);
        }

        private void Block(params int[] cells)
        {
            foreach (var cell in cells)
            {
                _grid.SetBlocked(cell, true);
            }
        }
    }
}
