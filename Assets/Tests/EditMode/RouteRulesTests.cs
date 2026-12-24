using System;
using ALS.Core;
using NUnit.Framework;
using UnityEngine;

namespace ALS.Tests.EditMode
{
    public class RouteRulesTests
    {
        private const string Sample =
            "{\"_steps\":[{\"_key\":\"a\"},{\"_key\":\"ghost\",\"_ghost\":true},{\"_key\":\"b\"}]}";

        [Test]
        public void PointsAtTheFirstOpenStep()
        {
            var steps = RouteScript.FromJson(Sample).Steps;
            Assert.AreEqual(0, RouteRules.Current(steps, _ => false));
            Assert.AreEqual(1, RouteRules.Current(steps, key => key == "a"));
            Assert.AreEqual(-1, RouteRules.Current(steps, _ => true));
        }

        [Test]
        public void SkipsAGhostThePlayerWalkedPast()
        {
            var steps = RouteScript.FromJson(Sample).Steps;
            Assert.AreEqual(0, RouteRules.Current(steps, key => key == "b"));
            Assert.AreEqual(-1, RouteRules.Current(steps, key => key != "ghost"));
        }

        [Test]
        public void SkipsAnUntakenPickupButKeepsARequiredDevice()
        {
            var first = Load(1);
            var after = RouteRules.Current(first, key => key == "Zone_A3");
            Assert.AreNotEqual("pickup:rifle_cache_A3", first[after].Key);
            var second = Load(2);
            var open = RouteRules.Current(second, key => key == "SB2" || key == "PC2");
            Assert.AreEqual("PC1", second[open].Key);
        }

        [Test]
        public void LeadsToTheFigureInTheDomeAfterTheRedCard()
        {
            var steps = Load(6);
            var lure = Array.Find(steps, step => step.IsLure);
            Assert.AreEqual("lyra:ch6", lure.Key);
            Assert.IsTrue(lure.IsGhost);
            var next = RouteRules.Current(steps, key => key is "BLUE" or "D3" or "RED" or "SB10");
            Assert.AreEqual(lure.Key, steps[next].Key);
        }

        [Test]
        public void KeepsOptionalStoryStepsFromBlockingTheWay()
        {
            var steps = Load(6);
            var next = RouteRules.Current(steps, key => key is "BLUE" or "D3" or "RED" or "D13");
            Assert.AreEqual("D16", steps[next].Key);
        }

        [Test]
        public void EveryRouteStandsOnOpenGround()
        {
            for (var chapter = 1; chapter <= 8; chapter++)
            {
                var map = Resources.Load<TextAsset>("Story/map" + chapter);
                var grid = MapGrid.FromJson(map.text);
                var steps = Load(chapter);
                Assert.IsNotEmpty(steps);
                foreach (var step in steps)
                {
                    Assert.IsTrue(IsNear(grid, new Vector2(step.WorldX, step.WorldZ)), $"ch{chapter} {step.Key}");
                }
            }
        }

        private static RouteStep[] Load(int chapter)
        {
            return RouteScript.FromJson(Resources.Load<TextAsset>("Story/route" + chapter).text).Steps;
        }

        private static bool IsNear(MapGrid grid, Vector2 spot)
        {
            const float slack = 4f;
            var offsets = new[] { Vector2.zero, Vector2.up, Vector2.down, Vector2.left, Vector2.right };
            return Array.Exists(offsets, offset => grid.Contains(spot + (offset * slack)));
        }
    }
}
