using ALS.Core;
using ALS.Enemies;
using NUnit.Framework;
using UnityEngine;

namespace ALS.Tests.EditMode
{
    public class AreaBrushTests
    {
        private const float Spacing = 1.5f;

        [TestCase(BossShape.Circle, 0f, 5f)]
        [TestCase(BossShape.Cone, 90f, 16f)]
        [TestCase(BossShape.Lanes, 3f, 30f)]
        [TestCase(BossShape.Dash, 7f, 34f)]
        [TestCase(BossShape.Ring, 2f, 14f)]
        public void EveryPointLandsInsideTheDangerArea(BossShape shape, float width, float reach)
        {
            var heading = new Vector3(0.6f, 0f, 0.8f);
            var area = new BossArea(shape, new Vector3(4f, 0f, -2f), heading, new Vector2(width, reach));
            var count = AreaBrush.CountFor(area, Spacing);

            for (var index = 0; index < count; index++)
            {
                Assert.IsTrue(area.Contains(AreaBrush.PoseAt(area, index, count).position), index.ToString());
            }
        }

        [Test]
        public void LanePointsRunFromTheBossOutward()
        {
            var lane = new BossArea(BossShape.Lanes, Vector3.zero, Vector3.forward, new Vector2(3f, 30f));
            var count = AreaBrush.CountFor(lane, Spacing);
            var last = 0f;

            for (var index = 0; index < count; index++)
            {
                var along = AreaBrush.PoseAt(lane, index, count).position.z;
                Assert.Greater(along, last);
                last = along;
            }
        }

        [Test]
        public void HugeRingsStayWithinThePointBudget()
        {
            var ring = new BossArea(BossShape.Ring, Vector3.zero, Vector3.forward, new Vector2(2f, 200f));

            Assert.AreEqual(AreaBrush.MaxPoints, AreaBrush.CountFor(ring, Spacing));
        }

        [Test]
        public void TinyAreasStillGetOnePoint()
        {
            var circle = new BossArea(BossShape.Circle, Vector3.zero, Vector3.forward, new Vector2(0f, 0.1f));

            Assert.AreEqual(1, AreaBrush.CountFor(circle, Spacing));
        }
    }
}
