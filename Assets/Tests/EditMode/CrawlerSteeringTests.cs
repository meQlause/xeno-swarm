using ALS.Enemies;
using NUnit.Framework;
using UnityEngine;

namespace ALS.Tests.EditMode
{
    public class CrawlerSteeringTests
    {
        private readonly CrawlerSteering _steering = new CrawlerSteering(0.8f, 4f);

        [Test]
        public void SeeksGoalAtFullSpeed()
        {
            var velocity = _steering.Compute(Vector3.zero, new Vector3(10f, 0f, 0f), new Vector3[0], 3.5f);
            Assert.AreEqual(3.5f, velocity.x, 0.0001f);
            Assert.AreEqual(0f, velocity.z, 0.0001f);
        }

        [Test]
        public void NeighbourInsideRadiusPushesAway()
        {
            var neighbours = new[] { new Vector3(0.4f, 0f, 0f) };
            var velocity = _steering.Compute(Vector3.zero, new Vector3(10f, 0f, 0f), neighbours, 3.5f);
            Assert.Less(velocity.x, 3.5f);
        }

        [Test]
        public void CloseNeighbourAheadOutweighsSeek()
        {
            var neighbours = new[] { new Vector3(0.3f, 0f, 0f) };
            var velocity = _steering.Compute(Vector3.zero, new Vector3(10f, 0f, 0f), neighbours, 3.5f);
            Assert.Less(velocity.x, 0f);
        }

        [Test]
        public void NeighbourOutsideRadiusIsIgnored()
        {
            var neighbours = new[] { new Vector3(0f, 0f, 2f) };
            var velocity = _steering.Compute(Vector3.zero, new Vector3(10f, 0f, 0f), neighbours, 3.5f);
            Assert.AreEqual(3.5f, velocity.x, 0.0001f);
        }

        [Test]
        public void ResultNeverExceedsSpeed()
        {
            var neighbours = new[] { new Vector3(0f, 0f, 0.3f), new Vector3(0f, 0f, -0.3f), new Vector3(0.3f, 0f, 0f) };
            var velocity = _steering.Compute(Vector3.zero, new Vector3(-10f, 0f, 0f), neighbours, 3.5f);
            Assert.LessOrEqual(velocity.magnitude, 3.5f + 0.0001f);
        }

        [Test]
        public void HeightDifferenceIsIgnored()
        {
            var velocity = _steering.Compute(Vector3.zero, new Vector3(0f, 5f, 4f), new Vector3[0], 2f);
            Assert.AreEqual(0f, velocity.y, 0.0001f);
            Assert.AreEqual(2f, velocity.z, 0.0001f);
        }
    }
}
