using ALS.Weapons;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace ALS.Tests.EditMode
{
    public class HeavyPickupModelTests
    {
        private GameObject _root;
        private GameObject _rifle;
        private GameObject _flamer;
        private HeavyPickup _pickup;

        [SetUp]
        public void SetUp()
        {
            _root = new GameObject("pickup");
            _rifle = new GameObject("rifle");
            _flamer = new GameObject("flamer");
            var models = _root.AddComponent<HeavyModels>();
            var serialized = new SerializedObject(models);
            var entries = serialized.FindProperty("_models");
            entries.arraySize = 2;
            Assign(entries.GetArrayElementAtIndex(0), "rifle", _rifle);
            Assign(entries.GetArrayElementAtIndex(1), "flamer", _flamer);
            serialized.ApplyModifiedPropertiesWithoutUndo();
            _pickup = _root.AddComponent<HeavyPickup>();
            var pickupData = new SerializedObject(_pickup);
            pickupData.FindProperty("_models").objectReferenceValue = models;
            pickupData.ApplyModifiedPropertiesWithoutUndo();
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(_root);
            Object.DestroyImmediate(_rifle);
            Object.DestroyImmediate(_flamer);
        }

        [Test]
        public void DroppedPickupShowsTheModelOfItsWeapon()
        {
            _pickup.Place(new HeavyStack("flamer", 10, 20), Vector3.zero);
            Assert.IsTrue(_flamer.activeSelf);
            Assert.IsFalse(_rifle.activeSelf);
            _pickup.Place(new HeavyStack("rifle", 10, 20), Vector3.zero);
            Assert.IsTrue(_rifle.activeSelf);
            Assert.IsFalse(_flamer.activeSelf);
        }

        [Test]
        public void PlacedPickupShowsItsOwnWeaponWhenBound()
        {
            var serialized = new SerializedObject(_pickup);
            serialized.FindProperty("_weaponId").stringValue = "rifle";
            serialized.ApplyModifiedPropertiesWithoutUndo();
            _pickup.Bind(_root.transform);
            Assert.IsTrue(_rifle.activeSelf);
            Assert.IsFalse(_flamer.activeSelf);
        }

        private static void Assign(SerializedProperty entry, string weaponId, GameObject model)
        {
            entry.FindPropertyRelative("_weaponId").stringValue = weaponId;
            entry.FindPropertyRelative("_model").objectReferenceValue = model;
        }
    }
}
