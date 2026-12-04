using ALS.Weapons;
using NUnit.Framework;
using UnityEngine;

namespace ALS.Tests.EditMode
{
    public class BoltImpactTests
    {
        private GameObject _box;
        private BoxCollider _collider;

        [SetUp]
        public void CreateBox()
        {
            _box = new GameObject("ImpactBox");
            _box.transform.position = new Vector3(0f, 0.5f, 0f);
            _collider = _box.AddComponent<BoxCollider>();
            Physics.SyncTransforms();
        }

        [TearDown]
        public void DestroyBox()
        {
            Object.DestroyImmediate(_box);
        }

        [Test]
        public void CameraRayThroughTheTipLandsOnTheVisibleFace()
        {
            var point = BoltImpact.Resolve(
                _collider,
                new Vector3(0f, 10f, -10f),
                new Vector3(0f, 1f, -1f),
                Vector3.zero
            );
            Assert.AreEqual(-0.5f, point.z, 0.001f);
            Assert.AreEqual(0.5f, point.y, 0.001f);
        }

        [Test]
        public void MissFallsBackToTheClosestPointOnTheCollider()
        {
            var point = BoltImpact.Resolve(
                _collider,
                new Vector3(0f, 10f, -10f),
                new Vector3(5f, 1f, -1f),
                Vector3.zero
            );
            Assert.AreEqual(new Vector3(0.5f, 1f, -0.5f), point);
        }
    }
}
