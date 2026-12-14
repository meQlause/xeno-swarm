using System.Reflection;
using ALS.Map;
using NUnit.Framework;
using UnityEngine;

namespace ALS.Tests.EditMode
{
    public class SupplyDropPodTests
    {
        private GameObject _podObject;
        private SupplyDropPod _pod;

        [SetUp]
        public void SetUp()
        {
            _podObject = new GameObject("SupplyDropPodTest");
            _pod = _podObject.AddComponent<SupplyDropPod>();
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(_podObject);
        }

        [Test]
        public void LaunchSetsInitialHeightAndAvailability()
        {
            var target = new Vector3(4f, 0f, -3f);
            _pod.Launch(target, "Railgun", null, null);
            Assert.IsTrue(_pod.IsAvailable);
            Assert.AreEqual(target, _pod.LandingPosition);
            Assert.AreEqual("Railgun", _pod.WeaponId);
            Assert.Greater(_podObject.transform.position.y, target.y + 15f);
        }

        [Test]
        public void TickCollectsOnlyAfterLandingWithinRadius()
        {
            var target = new Vector3(2f, 0f, 5f);
            string collected = null;
            var landedCount = 0;
            _pod.Landed += _ => landedCount++;
            _pod.Launch(target, "Flamer", null, weaponId => collected = weaponId);
            _pod.Tick(target);
            Assert.IsNull(collected);
            var landMethod = typeof(SupplyDropPod).GetMethod("Land", BindingFlags.Instance | BindingFlags.NonPublic);
            Assert.IsNotNull(landMethod);
            landMethod.Invoke(_pod, null);
            Assert.AreEqual(1, landedCount);
            _pod.Tick(target + new Vector3(3f, 0f, 0f));
            Assert.IsNull(collected);
            _pod.Tick(target + new Vector3(1.5f, 0f, 0f));
            Assert.AreEqual("Flamer", collected);
            Assert.IsFalse(_pod.IsAvailable);
            Assert.IsFalse(_podObject.activeSelf);
        }
    }
}
