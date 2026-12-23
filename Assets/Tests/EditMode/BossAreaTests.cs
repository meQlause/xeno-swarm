using System.Collections.Generic;
using ALS.Core;
using ALS.Enemies;
using NUnit.Framework;
using UnityEngine;

namespace ALS.Tests.EditMode
{
    public class BossAreaTests
    {
        private static readonly BossSight _sight = new BossSight(Vector3.zero, new Vector3(0f, 0f, 10f), Vector3.right);

        private readonly List<BossArea> _areas = new List<BossArea>();

        [TestCase(BossShape.Circle, 0f, -7f, true)]
        [TestCase(BossShape.Circle, 0f, 9f, false)]
        [TestCase(BossShape.Cone, 1f, 6f, true)]
        [TestCase(BossShape.Cone, 6f, 1f, false)]
        [TestCase(BossShape.Lanes, 14f, 6f, true)]
        [TestCase(BossShape.Lanes, 0f, -1f, false)]
        [TestCase(BossShape.Ring, 0f, 2f, false)]
        public void AreaCoversOnlyItsShape(BossShape shape, float pointX, float pointZ, bool expected)
        {
            var area = new BossArea(shape, Vector3.zero, Vector3.forward, new Vector2(30f, 8f));
            var ring = new BossArea(BossShape.Ring, Vector3.zero, Vector3.forward, new Vector2(2f, 8f));
            var tested = shape == BossShape.Ring ? ring : area;

            Assert.AreEqual(expected, tested.Contains(new Vector3(pointX, 0f, pointZ)));
        }

        [Test]
        public void GrowingRingReachesOneBandAtATime()
        {
            var ring = new BossArea(BossShape.Ring, Vector3.zero, Vector3.forward, new Vector2(2f, 2f));
            var point = new Vector3(0f, 0f, 9.5f);

            Assert.IsFalse(ring.Contains(point));
            Assert.IsTrue(ring.WithReach(10f).Contains(point));
            Assert.IsFalse(ring.WithReach(14f).Contains(point));
        }

        [Test]
        public void SpokesStartAtTheBossAndAlwaysCoverTheTarget()
        {
            Fill("{\"_shape\":2,\"_reach\":14,\"_width\":3.5,\"_count\":6,\"_spread\":60}");

            Assert.AreEqual(6, _areas.Count);
            Assert.IsTrue(_areas[0].Contains(_sight.Target));
            Assert.IsFalse(CoversAny(Quaternion.Euler(0f, 30f, 0f) * _sight.Target));
        }

        [Test]
        public void AimedLanesCrossTheTargetFromFarAway()
        {
            Fill("{\"_shape\":2,\"_reach\":36,\"_width\":4,\"_count\":2,\"_spread\":90,\"_aimsAtTarget\":true}");

            Assert.AreEqual(2, _areas.Count);
            Assert.IsTrue(_areas[0].Contains(_sight.Target));
            Assert.IsTrue(_areas[1].Contains(_sight.Target));
        }

        [Test]
        public void RainFallsOnTheTargetFirstAndScattersTheRest()
        {
            Fill("{\"_shape\":4,\"_reach\":5,\"_width\":12,\"_count\":5}");

            Assert.AreEqual(5, _areas.Count);
            Assert.AreEqual(_sight.Target, _areas[0].Origin);
            for (var index = 1; index < _areas.Count; index++)
            {
                Assert.LessOrEqual(Vector3.Distance(_areas[index].Origin, _sight.Target), 12f);
            }
        }

        [Test]
        public void SummonMarksNoGround()
        {
            Fill("{\"_shape\":6}");

            Assert.IsEmpty(_areas);
        }

        private bool CoversAny(Vector3 point) => _areas.Exists(area => area.Contains(point));

        private void Fill(string move)
        {
            BossAim.Fill(_areas, JsonUtility.FromJson<BossMove>(move), _sight, new UnityRandomSource());
        }
    }
}
