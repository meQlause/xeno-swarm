using ALS.Core;
using ALS.Feedback;
using ALS.Game;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace ALS.Tests.EditMode
{
    public class DeathVariantVfxTests
    {
        private const string FeedbackPath = "Assets/Data/Feedback/Feedback.asset";

        [Test]
        public void FeedbackAssetHasAllFiveDeathVariantPrefabsWired()
        {
            var data = AssetDatabase.LoadAssetAtPath<FeedbackData>(FeedbackPath);
            Assert.IsNotNull(data);
            Assert.AreEqual("ScorchDecal", data.ScorchDecalPrefab.name);
            Assert.AreEqual("FrostDecal", data.FrostDecalPrefab.name);
            Assert.AreEqual("AcidPuddle", data.AcidPuddlePrefab.name);
            Assert.AreEqual("AshHusk", data.AshHuskPrefab.name);
            Assert.AreEqual("IceShards", data.IceShardsPrefab.name);
            Assert.GreaterOrEqual(
                data.ScorchDecalPrefab.GetComponentInChildren<Renderer>().sharedMaterial.renderQueue,
                3000
            );
            Assert.GreaterOrEqual(
                data.FrostDecalPrefab.GetComponentInChildren<Renderer>().sharedMaterial.renderQueue,
                3000
            );
        }

        [Test]
        public void SurfaceDecalPoolBindsPrefabsAndFallsBackWhenNull()
        {
            var data = AssetDatabase.LoadAssetAtPath<FeedbackData>(FeedbackPath);
            var host = new GameObject("SurfaceDecalTestHost");
            var fallbackHost = new GameObject("SurfaceDecalFallbackHost");
            try
            {
                var pool = host.AddComponent<SurfaceDecalPool>();
                pool.Bind(data);
                pool.Spawn(DamageKind.Cryo, Vector3.zero, 1.5f);
                pool.Spawn(DamageKind.Acid, Vector3.right, 1.5f);
                pool.Spawn(DamageKind.Fire, Vector3.forward, 1.5f);
                Assert.AreEqual(3, host.transform.childCount);
                var frostChild = host.transform.GetChild(0).GetChild(0);
                Assert.AreEqual("FrostDecal(Clone)", frostChild.name);
                Assert.AreEqual(270f, frostChild.localEulerAngles.x, 0.5f);

                var fallbackPool = fallbackHost.AddComponent<SurfaceDecalPool>();
                fallbackPool.Spawn(DamageKind.Fire, Vector3.zero, 1f);
                Assert.AreEqual(1, fallbackHost.transform.childCount);
                Assert.IsNotNull(fallbackHost.transform.GetChild(0).GetComponentInChildren<Renderer>());
            }
            finally
            {
                Object.DestroyImmediate(host);
                Object.DestroyImmediate(fallbackHost);
            }
        }

        [Test]
        public void DeathVariantPoolBindsPrefabsAndFallsBackWhenNull()
        {
            var data = AssetDatabase.LoadAssetAtPath<FeedbackData>(FeedbackPath);
            var host = new GameObject("DeathVariantTestHost");
            var fallbackHost = new GameObject("DeathVariantFallbackHost");
            try
            {
                var pool = host.AddComponent<DeathVariantPool>();
                pool.Bind(data);
                pool.Play(Vector3.zero, DamageKind.Plasma, false);
                Assert.AreEqual(0, host.transform.childCount);

                pool.Play(Vector3.zero, DamageKind.Cryo, false);
                pool.Play(Vector3.right, DamageKind.Acid, false);
                pool.Play(Vector3.forward, DamageKind.Fire, false);
                Assert.AreEqual(3, host.transform.childCount);
                Assert.AreEqual("IceShards(Clone)", host.transform.GetChild(0).GetChild(0).name);
                Assert.AreEqual("AcidPuddle(Clone)", host.transform.GetChild(1).GetChild(0).name);
                Assert.AreEqual("AshHusk(Clone)", host.transform.GetChild(2).GetChild(0).name);

                var fallbackPool = fallbackHost.AddComponent<DeathVariantPool>();
                fallbackPool.Play(Vector3.zero, DamageKind.Fire, false);
                Assert.AreEqual(1, fallbackHost.transform.childCount);
                Assert.IsNotNull(fallbackHost.transform.GetChild(0).GetComponentInChildren<Renderer>());
            }
            finally
            {
                Object.DestroyImmediate(host);
                Object.DestroyImmediate(fallbackHost);
            }
        }

        [Test]
        public void CombatVfxWiringBindsDecalAndDeathPoolsFromFeedbackData()
        {
            var data = AssetDatabase.LoadAssetAtPath<FeedbackData>(FeedbackPath);
            var shakerHost = new GameObject("CameraShakerHost");
            GameObject vfxHost = null;
            try
            {
                var shaker = shakerHost.AddComponent<CameraShaker>();
                _ = new CombatVfxWiring(shaker, data);
                vfxHost = GameObject.Find("CombatVfx");
                Assert.IsNotNull(vfxHost);
                var decals = vfxHost.GetComponent<SurfaceDecalPool>();
                var deaths = vfxHost.GetComponent<DeathVariantPool>();
                decals.Spawn(DamageKind.Cryo, Vector3.zero, 1f);
                deaths.Play(Vector3.zero, DamageKind.Acid, false);
                Assert.AreEqual(2, vfxHost.transform.childCount);
                Assert.AreEqual("FrostDecal(Clone)", vfxHost.transform.GetChild(0).GetChild(0).name);
                Assert.AreEqual("AcidPuddle(Clone)", vfxHost.transform.GetChild(1).GetChild(0).name);
            }
            finally
            {
                Object.DestroyImmediate(vfxHost);
                Object.DestroyImmediate(shakerHost);
            }
        }

        [Test]
        public void SurfaceDecalPoolClampsLargeRadiusScale()
        {
            var host = new GameObject("SurfaceDecalClampHost");
            try
            {
                var pool = host.AddComponent<SurfaceDecalPool>();
                pool.Spawn(DamageKind.Fire, Vector3.zero, 10f);
                var decal = host.transform.GetChild(0);
                Assert.LessOrEqual(decal.localScale.x, 3.2f);
                Assert.LessOrEqual(decal.localScale.z, 3.2f);
            }
            finally
            {
                Object.DestroyImmediate(host);
            }
        }
    }
}
