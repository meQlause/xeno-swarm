using ALS.Navigation;
using NUnit.Framework;
using UnityEngine;

namespace ALS.Tests.EditMode
{
    public class FlowLayerTests
    {
        private const float GroundLevel = 30f;
        private const float WalkerLevel = 4f;
        private const float Lift = 0.5f;
        private FlowLayer _layer;

        [SetUp]
        public void CreateLayer()
        {
            var grid = new NavGrid(new Vector3(-5f, 0f, -5f), 1f, 10, 10);
            for (var cell = 0; cell < grid.Count; cell++)
            {
                grid.SetGround(cell, GroundLevel);
            }

            _layer = new FlowLayer(grid, 1f, 2f);
        }

        [TestCase(0f, 0f)]
        [TestCase(-5f, -5f)]
        [TestCase(4.9f, 4.9f)]
        public void AWalkerInsideTheGridStandsOnItsGround(float eastward, float northward)
        {
            var feet = _layer.Grounded(new Vector3(eastward, WalkerLevel, northward), Lift);
            Assert.That(feet, Is.EqualTo(new Vector3(eastward, GroundLevel + Lift, northward)));
        }

        [TestCase(5.1f, 0f)]
        [TestCase(-5.1f, 0f)]
        [TestCase(0f, 200f)]
        [TestCase(0f, -200f)]
        public void AWalkerOutsideTheGridKeepsItsOwnHeight(float eastward, float northward)
        {
            var place = new Vector3(eastward, WalkerLevel, northward);
            Assert.That(_layer.Grounded(place, Lift), Is.EqualTo(place));
        }
    }
}
