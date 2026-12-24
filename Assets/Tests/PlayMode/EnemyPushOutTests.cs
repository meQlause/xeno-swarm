using System.Collections;
using ALS.Player;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace ALS.Tests.PlayMode
{
    public class EnemyPushOutTests
    {
        private const int EnemyLayer = 8;
        private const int Frames = 90;
        private const float FrameSeconds = 1f / 60f;
        private const float PushSpeed = 8f;
        private const float LandingPush = 0.6f;
        private const float BossRadius = 2.4f;
        private const float FloorSize = 60f;
        private static readonly Vector3 _rig = new Vector3(0f, 1000f, 0f);
        private TerrainData _floorData;
        private GameObject _floor;
        private GameObject _boss;
        private CharacterController _kai;

        [SetUp]
        public void SetUp()
        {
            _floorData = new TerrainData { size = new Vector3(FloorSize, 1f, FloorSize) };
            _floor = Terrain.CreateTerrainGameObject(_floorData);
            _floor.transform.position = _rig + new Vector3(FloorSize * -0.5f, 0f, FloorSize * -0.5f);
            _boss = new GameObject("Boss") { layer = EnemyLayer };
            var bossBody = _boss.AddComponent<CapsuleCollider>();
            (bossBody.radius, bossBody.height, bossBody.center) = (BossRadius, 3.8f, new Vector3(0f, 1.8f, 0f));
            _kai = new GameObject("Kai").AddComponent<CharacterController>();
            (_kai.radius, _kai.height, _kai.center) = (0.4f, 1.8f, new Vector3(0f, 0.9f, 0f));
            _kai.transform.position = _rig;
        }

        [TearDown]
        public void TearDown()
        {
            Object.Destroy(_kai.gameObject);
            Object.Destroy(_boss);
            Object.Destroy(_floor);
            Object.Destroy(_floorData);
        }

        [UnityTest]
        public IEnumerator ABossOnTopOfKaiPushesKaiAsideAndNeverThroughTheFloor(
            [Values(0f, 0.2f, 0.5f, 1f, 2f)] float offset,
            [Values(true, false)] bool isLanding
        )
        {
            var pushOut = new EnemyPushOut(_kai, 1 << EnemyLayer, 4);
            pushOut.Float();
            _boss.transform.position = _rig + new Vector3(offset, 0f, 0f);
            Physics.SyncTransforms();
            yield return new WaitForFixedUpdate();
            if (isLanding)
            {
                pushOut.Land(LandingPush);
            }
            else
            {
                pushOut = new EnemyPushOut(_kai, 1 << EnemyLayer, 4);
            }

            for (var frame = 0; frame < Frames; frame++)
            {
                pushOut.Step(PushSpeed * FrameSeconds);
                _kai.Move(Physics.gravity * FrameSeconds);
                Assert.That(_kai.transform.position.y, Is.GreaterThan(_rig.y - 0.2f), $"frame {frame}");
                yield return null;
            }

            var gap = Vector3.ProjectOnPlane(_kai.transform.position - _boss.transform.position, Vector3.up);
            Assert.That(gap.magnitude, Is.GreaterThan(BossRadius));
            Assert.That(_kai.excludeLayers.value, Is.Zero);
        }
    }
}
