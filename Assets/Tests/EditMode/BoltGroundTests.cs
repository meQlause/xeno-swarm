using ALS.Weapons;
using NUnit.Framework;
using UnityEngine;

namespace ALS.Tests.EditMode
{
    public class BoltGroundTests
    {
        private const int GroundLayer = 10;

        private GameObject _hill;

        [SetUp]
        public void CreateHill()
        {
            _hill = GameObject.CreatePrimitive(PrimitiveType.Cube);
            _hill.layer = GroundLayer;
            _hill.transform.position = new Vector3(0f, 4.5f, 0f);
            _hill.transform.localScale = new Vector3(10f, 1f, 10f);
            Physics.SyncTransforms();
        }

        [TearDown]
        public void DestroyHill()
        {
            Object.DestroyImmediate(_hill);
        }

        [Test]
        public void ReportsTheGroundHeightUnderThePoint()
        {
            var ground = new BoltGround(1 << GroundLayer, 3f, 40f);
            Assert.AreEqual(5f, ground.Height(new Vector3(1f, 5.4f, 1f), 0f), 0.001f);
        }

        [Test]
        public void FallsBackWhereThereIsNoGroundLayer()
        {
            var ground = new BoltGround(1 << GroundLayer, 3f, 40f);
            Assert.AreEqual(0.4f, ground.Height(new Vector3(50f, 0.4f, 50f), 0.4f), 0.001f);
        }
    }
}
