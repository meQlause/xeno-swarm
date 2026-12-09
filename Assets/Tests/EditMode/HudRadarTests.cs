using ALS.Core;
using ALS.Game;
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
    }
}
