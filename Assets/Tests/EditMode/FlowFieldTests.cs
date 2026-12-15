using ALS.Navigation;
using NUnit.Framework;
using UnityEngine;

namespace ALS.Tests.EditMode
{
    public class FlowFieldTests
    {
        [Test]
        public void StraightLineWithoutObstacles()
        {
            var grid = Build("......", "......", "......");
            var field = Solve(grid, 5, 1);
            Assert.AreEqual(50, field.Distance(Cell(grid, 0, 1)));
            Assert.AreEqual(Vector3.right, field.Direction(Cell(grid, 0, 1)));
        }

        [Test]
        public void RoutesAroundWall()
        {
            var grid = Build("...#...", "...#...", "...#...", "...#...", ".......");
            var field = Solve(grid, 6, 0);
            Assert.IsTrue(Reaches(grid, field, Cell(grid, 0, 0)));
        }

        [Test]
        public void EscapesUShapedTrap()
        {
            var grid = Build(".......", ".#####.", ".#...#.", ".#...#.", ".#...#.", ".......");
            var field = Solve(grid, 3, 0);
            Assert.IsTrue(Reaches(grid, field, Cell(grid, 3, 3)));
        }

        [Test]
        public void UnreachableCellPointsStraightAtTarget()
        {
            var grid = Build("..#..", "..#..", "..#..");
            var field = Solve(grid, 4, 1);
            var cell = Cell(grid, 0, 1);
            Assert.AreEqual(FlowField.Unreached, field.Distance(cell));
            Assert.AreEqual(Vector3.right, field.Direction(cell));
        }

        [Test]
        public void DiagonalCannotCutBlockedCorner()
        {
            var grid = Build("..", "#.");
            var field = Solve(grid, 1, 1);
            Assert.AreEqual(10, field.Distance(Cell(grid, 1, 0)));
            Assert.AreEqual(20, field.Distance(Cell(grid, 0, 0)));
        }

        [Test]
        public void CellWalledInByCornersIsUnreachable()
        {
            var grid = Build(".#.", "#..", "...");
            var field = Solve(grid, 2, 2);
            Assert.AreEqual(FlowField.Unreached, field.Distance(Cell(grid, 0, 0)));
        }

        [Test]
        public void TwoTargetsFlowTowardTheNearerOne()
        {
            var grid = Build("........", "........", "........");
            var field = new FlowField(grid);
            field.Rebuild(new[] { Cell(grid, 0, 1), Cell(grid, 7, 1) });
            Assert.AreEqual(Vector3.left, field.Direction(Cell(grid, 2, 1)));
            Assert.AreEqual(Vector3.right, field.Direction(Cell(grid, 5, 1)));
            Assert.AreEqual(Vector3.zero, field.Direction(Cell(grid, 7, 1)));
        }

        [Test]
        public void BlockedTargetUsesNearestWalkableCell()
        {
            var grid = Build(".....", ".....", "..#..", ".....", ".....");
            var field = Solve(grid, 2, 2);
            var nearest = grid.NearestWalkable(Cell(grid, 2, 2));
            Assert.AreNotEqual(Cell(grid, 2, 2), nearest);
            Assert.AreEqual(0, field.Distance(nearest));
            Assert.IsTrue(Reaches(grid, field, Cell(grid, 0, 0)));
        }

        [Test]
        public void BlockedCellPointsToWalkableNeighbour()
        {
            var grid = Build("...", ".#.", "...");
            var field = Solve(grid, 2, 2);
            var direction = field.Direction(Cell(grid, 1, 1));
            Assert.Greater(direction.sqrMagnitude, 0.5f);
        }

        private static NavGrid Build(params string[] rows)
        {
            var grid = new NavGrid(Vector3.zero, 1f, rows[0].Length, rows.Length);
            for (var cellZ = 0; cellZ < rows.Length; cellZ++)
            {
                for (var cellX = 0; cellX < rows[0].Length; cellX++)
                {
                    grid.SetBlocked(Cell(grid, cellX, cellZ), rows[cellZ][cellX] == '#');
                }
            }

            return grid;
        }

        private static int Cell(NavGrid grid, int cellX, int cellZ)
        {
            return (cellZ * grid.Width) + cellX;
        }

        private static FlowField Solve(NavGrid grid, int targetX, int targetZ)
        {
            var field = new FlowField(grid);
            field.Rebuild(new[] { Cell(grid, targetX, targetZ) });
            return field;
        }

        private static bool Reaches(NavGrid grid, FlowField field, int start)
        {
            var cell = start;
            for (var step = 0; step < grid.Count; step++)
            {
                var direction = field.Direction(cell);
                if (direction == Vector3.zero)
                {
                    return true;
                }

                cell = grid.ToCell(grid.CellCenter(cell) + direction);
                Assert.IsFalse(grid.IsBlocked(cell));
            }

            return false;
        }
    }
}
