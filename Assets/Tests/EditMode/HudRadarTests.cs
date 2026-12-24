using ALS.Core;
using ALS.Enemies;
using ALS.Game;
using ALS.Navigation;
using ALS.UI;
using NUnit.Framework;
using UnityEngine;

namespace ALS.Tests.EditMode
{
    public class HudRadarTests
    {
        [Test]
        public void ProjectInsideRangeMapsCameraAlignedOffsetAndMeters()
        {
            var player = new Vector3(10f, 2f, 10f);
            var target = new Vector3(25f, 8f, 25f);
            var sample = RadarMath.Project(player, target, 45f, 50f);
            Assert.IsTrue(sample.HasTarget);
            Assert.IsTrue(sample.IsInRange);
            Assert.AreEqual(0f, sample.NormalizedOffset.x, 0.001f);
            Assert.AreEqual(Mathf.Sqrt(450f) / 50f, sample.NormalizedOffset.y, 0.001f);
            Assert.AreEqual(21, RadarMath.DisplayMeters(sample.DistanceMeters));
        }

        [Test]
        public void ProjectOutsideRangeClampsToUnitRimAndPointsTowardTarget()
        {
            var player = Vector3.zero;
            var target = new Vector3(100f, 0f, 0f);
            var sample = RadarMath.Project(player, target, 0f, 45f);
            Assert.IsTrue(sample.HasTarget);
            Assert.IsFalse(sample.IsInRange);
            Assert.AreEqual(1f, sample.NormalizedOffset.magnitude, 0.001f);
            Assert.AreEqual(1f, sample.NormalizedOffset.x, 0.001f);
            Assert.AreEqual(0f, sample.NormalizedOffset.y, 0.001f);
            Assert.AreEqual(-90f, sample.RimAngleDegrees, 0.01f);
            Assert.AreEqual(100, RadarMath.DisplayMeters(sample.DistanceMeters));
        }

        [TestCase(45f, 45f, 0f)]
        [TestCase(135f, 45f, -90f)]
        [TestCase(-45f, 45f, 90f)]
        public void PlayerArrowAngleRotatesRelativeToCameraYaw(float playerYaw, float cameraYaw, float expected)
        {
            Assert.AreEqual(expected, RadarMath.PlayerArrowAngle(playerYaw, cameraYaw), 0.01f);
        }

        [Test]
        public void NoneSampleReportsNoTarget()
        {
            Assert.IsFalse(RadarSample.None.HasTarget);
        }

        [Test]
        public void TryPickNearestIgnoresCompletedAndPrefersClosestPrimaryOverFallbackExit()
        {
            var player = Vector3.zero;
            var candidates = new[]
            {
                new ObjectiveCandidate(new Vector3(5f, 0f, 0f), false, false, false),
                new ObjectiveCandidate(new Vector3(10f, 0f, 0f), true, true, false),
                new ObjectiveCandidate(new Vector3(40f, 100f, 0f), true, false, false),
                new ObjectiveCandidate(new Vector3(25f, 0f, 0f), true, false, false),
            };
            Assert.IsTrue(ChapterObjective.TryPickNearest(player, candidates, out var target));
            Assert.AreEqual(new Vector3(25f, 0f, 0f), target);
        }

        [Test]
        public void TryPickNearestFallsBackToExitThenReturnsFalseWhenNoneRemain()
        {
            var player = Vector3.zero;
            var onlyExit = new[]
            {
                new ObjectiveCandidate(new Vector3(20f, 0f, 0f), false, false, false),
                new ObjectiveCandidate(new Vector3(60f, 0f, 0f), true, true, false),
            };
            Assert.IsTrue(ChapterObjective.TryPickNearest(player, onlyExit, out var exitTarget));
            Assert.AreEqual(new Vector3(60f, 0f, 0f), exitTarget);
            var completed = new[] { new ObjectiveCandidate(new Vector3(60f, 0f, 0f), false, true, false) };
            Assert.IsFalse(ChapterObjective.TryPickNearest(player, completed, out _));
        }

        [Test]
        public void TryPickNearestIncludesUnlockedGatedExitInNearestComparison()
        {
            var player = new Vector3(0f, 0f, 1200f);
            var candidates = new[]
            {
                new ObjectiveCandidate(new Vector3(0f, 0f, 300f), true, false, false),
                new ObjectiveCandidate(new Vector3(0f, 0f, 1300f), true, true, true),
            };
            Assert.IsTrue(ChapterObjective.TryPickNearest(player, candidates, out var target));
            Assert.AreEqual(new Vector3(0f, 0f, 1300f), target);
        }

        [Test]
        public void CheckpointTrackReportsReachedStatePerCheckpoint()
        {
            var track = new CheckpointTrack(new[] { "cp1", "cp2" });
            Assert.IsFalse(track.IsReached("cp1"));
            track.TryReach("cp1");
            Assert.IsTrue(track.IsReached("cp1"));
            Assert.IsFalse(track.IsReached("cp2"));
        }

        [Test]
        public void TerrainMapShadesGroundRockAndTheOutside()
        {
            var map = new RadarTerrainMap();
            map.Bake(new RadarLens(Vector3.zero, 0f, 36f), world => world.x < 4f);
            var ground = PixelAt(map, -10f, 0f);
            var rock = PixelAt(map, 20f, 0f);
            Assert.AreEqual(0, map.Pixels[0].a);
            Assert.Greater(ground.g, rock.g);
            Assert.Greater(rock.a, ground.a);
        }

        [Test]
        public void TerrainMapRotatesSamplesWithCameraYawAndNavGridBounds()
        {
            var grid = new NavGrid(new Vector3(-10f, 0f, -10f), 2f, 10, 10);
            grid.SetBlocked(grid.ToCell(new Vector3(5f, 0f, 0f)), true);
            Assert.IsTrue(grid.IsWalkableAt(new Vector3(-2f, 0f, 0f)));
            Assert.IsFalse(grid.IsWalkableAt(new Vector3(5f, 0f, 0f)));
            Assert.IsFalse(grid.IsWalkableAt(new Vector3(40f, 0f, 0f)));

            var map = new RadarTerrainMap();
            map.Bake(new RadarLens(Vector3.zero, 90f, 36f), world => world.x < 4f);
            Assert.Greater(PixelAt(map, 0f, -12f).g, PixelAt(map, 0f, 12f).g);
        }

        [Test]
        public void FindsTheNearestWorkbenchOnTheGround()
        {
            var near = new GameObject("Near").AddComponent<Checkpoint>();
            var far = new GameObject("Far").AddComponent<Checkpoint>();
            near.transform.position = new Vector3(6f, 50f, 0f);
            far.transform.position = new Vector3(20f, 0f, 0f);
            Assert.IsTrue(WorkbenchCompass.TryFindNearest(new[] { far, near }, Vector3.zero, out var place));
            Assert.AreEqual(near.transform.position, place);
            Assert.IsFalse(WorkbenchCompass.TryFindNearest(new Checkpoint[0], Vector3.zero, out _));
            Object.DestroyImmediate(near.gameObject);
            Object.DestroyImmediate(far.gameObject);
        }

        [TestCase(GhostState.Moving, true)]
        [TestCase(GhostState.Telling, true)]
        [TestCase(GhostState.Hidden, false)]
        [TestCase(GhostState.Dying, false)]
        public void RadarNeverGivesAwayHiddenAliens(GhostState state, bool expected)
        {
            Assert.AreEqual(expected, GhostRules.IsInSight(state));
        }

        [Test]
        public void SeaFloodLeavesEnclosedRocksAlone()
        {
            var ground = new bool[25];
            foreach (var index in new[] { 6, 7, 8, 11, 13, 16, 17, 18 })
            {
                ground[index] = true;
            }

            var sea = MapSea.Flood(ground, 5);
            Assert.IsTrue(sea[0]);
            Assert.IsTrue(sea[24]);
            Assert.IsFalse(sea[12]);
            Assert.IsFalse(sea[6]);
        }

        private static Color32 PixelAt(RadarTerrainMap map, float right, float forward)
        {
            var middle = RadarTerrainMap.Resolution / 2;
            var step = middle / 36f;
            var column = middle + Mathf.RoundToInt(right * step);
            var row = middle + Mathf.RoundToInt(forward * step);
            return map.Pixels[(row * RadarTerrainMap.Resolution) + column];
        }
    }
}
