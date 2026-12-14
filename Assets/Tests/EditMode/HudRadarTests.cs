using ALS.Core;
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
        public void TerrainMapMarksWalkableBoundaryBlockedAndOutsidePixels()
        {
            var map = new RadarTerrainMap();
            map.Bake(Vector3.zero, 0f, 36f, world => world.x < 4f);
            var pixels = map.Pixels;
            var corner = pixels[0];
            var walkable = pixels[(32 * RadarTerrainMap.Resolution) + 28];
            var blocked = pixels[(32 * RadarTerrainMap.Resolution) + 40];
            var hasBoundary = false;
            for (var col = 30; col < 38; col++)
            {
                var sample = pixels[(32 * RadarTerrainMap.Resolution) + col];
                if (sample.r == 110 && sample.g == 220 && sample.b == 235)
                {
                    hasBoundary = true;
                }
            }

            Assert.AreEqual(0, corner.a);
            Assert.AreEqual(new Color32(22, 58, 66, 155), walkable);
            Assert.AreEqual(new Color32(6, 14, 18, 175), blocked);
            Assert.IsTrue(hasBoundary);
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
            map.Bake(Vector3.zero, 90f, 36f, world => world.x < 4f);
            var upPixel = map.Pixels[(44 * RadarTerrainMap.Resolution) + 32];
            var downPixel = map.Pixels[(20 * RadarTerrainMap.Resolution) + 32];
            Assert.AreEqual(new Color32(6, 14, 18, 175), upPixel);
            Assert.AreEqual(new Color32(22, 58, 66, 155), downPixel);
        }
    }
}
