using System.Collections.Generic;
using System.Reflection;
using ALS.Combat;
using ALS.Core;
using ALS.Weapons;
using NUnit.Framework;
using UnityEngine;

namespace ALS.Tests.EditMode
{
    public class BoltBlastTests
    {
        private const int PlayerLayer = 0;
        private const int EnemyLayer = 8;
        private const int PropsLayer = 9;

        private readonly List<GameObject> _objects = new List<GameObject>();
        private WeaponData _data;
        private BoltBlast _blast;

        [SetUp]
        public void CreateBlast()
        {
            _data = ScriptableObject.CreateInstance<WeaponData>();
            SetField("_damage", 10);
            SetField("_blastMask", (LayerMask)((1 << PlayerLayer) | (1 << EnemyLayer)));
            _blast = new BoltBlast(_data, new DamageRules(new UnityRandomSource()));
        }

        [TearDown]
        public void Cleanup()
        {
            _objects.ForEach(Object.DestroyImmediate);
            Object.DestroyImmediate(_data);
        }

        [Test]
        public void BlastDamagesThePlayerLayerInsideTheRadius()
        {
            var player = Spawn(PlayerLayer, new Vector3(1f, 0f, 0f));
            Detonate();
            Assert.AreEqual(4, player.Total);
        }

        [Test]
        public void BlastStillDamagesEnemies()
        {
            var enemy = Spawn(EnemyLayer, new Vector3(0f, 0f, 1f));
            Detonate();
            Assert.AreEqual(4, enemy.Total);
        }

        [Test]
        public void BlastSkipsLayersOutsideTheMask()
        {
            var prop = Spawn(PropsLayer, new Vector3(0.5f, 0f, 0f));
            Detonate();
            Assert.AreEqual(0, prop.Total);
        }

        [Test]
        public void BlastSkipsTargetsOutsideTheRadius()
        {
            var player = Spawn(PlayerLayer, new Vector3(4f, 0f, 0f));
            Detonate();
            Assert.AreEqual(0, player.Total);
        }

        private void Detonate()
        {
            Physics.SyncTransforms();
            _blast.Detonate(Vector3.zero, 0f);
        }

        private BlastTarget Spawn(int layer, Vector3 position)
        {
            var made = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            made.layer = layer;
            made.transform.position = position;
            _objects.Add(made);
            return made.AddComponent<BlastTarget>();
        }

        private void SetField(string fieldName, object value)
        {
            typeof(WeaponData)
                .GetField(fieldName, BindingFlags.NonPublic | BindingFlags.Instance)
                .SetValue(_data, value);
        }

        private class BlastTarget : MonoBehaviour, IDamageable
        {
            public int Total { get; private set; }

            public void ReceiveDamage(DamageInfo info)
            {
                Total += info.Amount;
            }
        }
    }
}
