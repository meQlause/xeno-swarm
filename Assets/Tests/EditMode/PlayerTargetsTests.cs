using System.Collections.Generic;
using ALS.Combat;
using ALS.Core;
using NUnit.Framework;
using UnityEngine;

namespace ALS.Tests.EditMode
{
    public class PlayerTargetsTests
    {
        private readonly List<GameObject> _created = new List<GameObject>();
        private readonly List<int> _counts = new List<int>();
        private PlayerTargets _targets;

        [SetUp]
        public void SetUp()
        {
            _targets = new PlayerTargets();
            _counts.Clear();
            _targets.CountChanged += _counts.Add;
        }

        [TearDown]
        public void TearDown()
        {
            foreach (var instance in _created)
            {
                Object.DestroyImmediate(instance);
            }

            _created.Clear();
        }

        [Test]
        public void EmptyRegistryHasNoNearestTarget()
        {
            Assert.IsFalse(_targets.TryGetNearest(Vector3.zero, out _));
            Assert.AreEqual(0, _targets.Count);
        }

        [Test]
        public void AddAndRemoveRaiseTheNewCount()
        {
            var first = Spawn(Vector3.zero);
            var second = Spawn(Vector3.right);
            _targets.Add(first);
            _targets.Add(second);
            _targets.Remove(first);
            Assert.AreEqual(new[] { 1, 2, 1 }, _counts);
        }

        [Test]
        public void RemovingAnUnknownBodyChangesNothing()
        {
            _targets.Remove(Spawn(Vector3.zero));
            Assert.IsEmpty(_counts);
        }

        [Test]
        public void NearestFollowsTheMovingBodies()
        {
            var left = Spawn(new Vector3(-10f, 0f, 0f));
            var right = Spawn(new Vector3(10f, 0f, 0f));
            _targets.Add(left);
            _targets.Add(right);
            Assert.IsTrue(_targets.TryGetNearest(new Vector3(-8f, 0f, 0f), out var nearest));
            Assert.AreSame(left, nearest.Body);
            left.position = new Vector3(30f, 0f, 0f);
            Assert.IsTrue(_targets.TryGetNearest(new Vector3(-8f, 0f, 0f), out nearest));
            Assert.AreSame(right, nearest.Body);
        }

        [Test]
        public void MissingReachNeverBlocksMelee()
        {
            _targets.Add(Spawn(Vector3.zero));
            _targets.TryGetNearest(Vector3.zero, out var target);
            Assert.IsFalse(target.IsOutOfReach);
            Assert.IsNull(target.Victim);
        }

        [Test]
        public void TargetsAreReadableThroughTheSourceInterface()
        {
            _targets.Add(Spawn(new Vector3(3f, 0f, 4f)));
            ITargetSource source = _targets;
            Assert.AreEqual(1, source.Count);
            Assert.AreEqual(new Vector3(3f, 0f, 4f), source.PositionAt(0));
        }

        private Transform Spawn(Vector3 position)
        {
            var instance = new GameObject("PlayerTarget");
            instance.transform.position = position;
            _created.Add(instance);
            return instance.transform;
        }
    }
}
