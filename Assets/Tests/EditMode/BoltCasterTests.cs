using System.Collections.Generic;
using System.Reflection;
using ALS.Weapons;
using NUnit.Framework;
using UnityEngine;

namespace ALS.Tests.EditMode
{
    public class BoltCasterTests
    {
        private const int EnemyLayer = 8;
        private const int PropsLayer = 9;
        private const int GroundLayer = 10;

        private readonly List<GameObject> _objects = new List<GameObject>();
        private WeaponData _data;
        private BoltCaster _caster;
        private Transform _shooter;

        [SetUp]
        public void CreateCaster()
        {
            _data = ScriptableObject.CreateInstance<WeaponData>();
            SetField("_enemyMask", (LayerMask)(1 << EnemyLayer));
            SetField("_blockMask", (LayerMask)((1 << PropsLayer) | (1 << GroundLayer) | 1));
            _caster = new BoltCaster(_data);
            _shooter = Make(PrimitiveType.Capsule, 0, new Vector3(0f, 1f, 0f), Vector3.one).transform;
        }

        [TearDown]
        public void Cleanup()
        {
            _objects.ForEach(Object.DestroyImmediate);
            Object.DestroyImmediate(_data);
        }

        [Test]
        public void EnemyFarAboveTheFlightLineIsHit()
        {
            Make(PrimitiveType.Capsule, EnemyLayer, new Vector3(0f, 8f, 6f), Vector3.one);
            Assert.IsTrue(CastForward(out var hit));
            Assert.AreEqual(EnemyLayer, hit.Collider.gameObject.layer);
        }

        [Test]
        public void EnemyFarBelowTheFlightLineIsHit()
        {
            Make(PrimitiveType.Capsule, EnemyLayer, new Vector3(0f, -6f, 6f), Vector3.one);
            Assert.IsTrue(CastForward(out var hit));
            Assert.AreEqual(EnemyLayer, hit.Collider.gameObject.layer);
        }

        [Test]
        public void EnemyBesideThePathIsMissed()
        {
            Make(PrimitiveType.Capsule, EnemyLayer, new Vector3(3f, 0.4f, 6f), Vector3.one);
            Assert.IsFalse(CastForward(out _));
        }

        [Test]
        public void RidgeBetweenShooterAndEnemyBlocksTheBolt()
        {
            Make(PrimitiveType.Cube, GroundLayer, new Vector3(0f, 1f, 4f), new Vector3(8f, 4f, 1f));
            Make(PrimitiveType.Capsule, EnemyLayer, new Vector3(0f, 0.4f, 8f), Vector3.one);
            Assert.IsTrue(CastForward(out var hit));
            Assert.AreEqual(GroundLayer, hit.Collider.gameObject.layer);
        }

        [Test]
        public void EnemyInFrontOfTheRidgeIsStillHit()
        {
            Make(PrimitiveType.Cube, GroundLayer, new Vector3(0f, 1f, 8f), new Vector3(8f, 4f, 1f));
            Make(PrimitiveType.Capsule, EnemyLayer, new Vector3(0f, 0.4f, 4f), Vector3.one);
            Assert.IsTrue(CastForward(out var hit));
            Assert.AreEqual(EnemyLayer, hit.Collider.gameObject.layer);
        }

        [Test]
        public void SlopeUnderTheShooterDoesNotStopTheBoltAtTheMuzzle()
        {
            var ramp = Make(PrimitiveType.Cube, GroundLayer, new Vector3(0f, 2.35f, 6f), new Vector3(8f, 0.2f, 20f));
            ramp.transform.rotation = Quaternion.Euler(-Mathf.Atan(0.4f) * Mathf.Rad2Deg, 0f, 0f);
            Physics.SyncTransforms();
            var flight = BoltRules.FlightDirection(Vector3.forward, 0.4f);
            Assert.IsFalse(_caster.TryCast(new BoltPath(new Vector3(0f, 0.7f, 0.6f), flight, 8f), _shooter, out _));
        }

        [Test]
        public void ShootersOwnColliderIsNeverHit()
        {
            Physics.SyncTransforms();
            Assert.IsFalse(
                _caster.TryCast(new BoltPath(new Vector3(0f, 1f, -3f), Vector3.forward, 5f), _shooter, out _)
            );
        }

        private bool CastForward(out BoltHit hit)
        {
            Physics.SyncTransforms();
            return _caster.TryCast(new BoltPath(new Vector3(0f, 0.4f, 0.6f), Vector3.forward, 12f), _shooter, out hit);
        }

        private GameObject Make(PrimitiveType type, int layer, Vector3 position, Vector3 scale)
        {
            var made = GameObject.CreatePrimitive(type);
            made.layer = layer;
            made.transform.position = position;
            made.transform.localScale = scale;
            _objects.Add(made);
            return made;
        }

        private void SetField(string fieldName, object value)
        {
            typeof(WeaponData)
                .GetField(fieldName, BindingFlags.NonPublic | BindingFlags.Instance)
                .SetValue(_data, value);
        }
    }
}
