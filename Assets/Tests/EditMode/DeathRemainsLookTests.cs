using ALS.Enemies;
using ALS.Feedback;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace ALS.Tests.EditMode
{
    public class DeathRemainsLookTests
    {
        private const string FeedbackPath = "Assets/Data/Feedback/Feedback.asset";
        private const string CrawlerPath = "Assets/Data/Enemies/XenoCrawler.asset";
        private const int TransparentQueue = 3000;

        [Test]
        public void SporeCloudLetsTheGroundShowThrough()
        {
            var spores = AssetDatabase.LoadAssetAtPath<EnemyData>(CrawlerPath).Aliens.Sporeling;
            var renderers = spores.Cloud.GetComponentsInChildren<Renderer>();
            Assert.IsNotEmpty(renderers);
            foreach (var renderer in renderers)
            {
                Assert.GreaterOrEqual(renderer.sharedMaterial.renderQueue, TransparentQueue, renderer.name);
            }
        }

        [Test]
        public void SporeCloudFadesBeforeItStopsHurting()
        {
            var spores = AssetDatabase.LoadAssetAtPath<EnemyData>(CrawlerPath).Aliens.Sporeling;
            foreach (var system in spores.Cloud.GetComponentsInChildren<ParticleSystem>())
            {
                var start = system.main;
                Assert.IsFalse(start.loop, system.name);
                Assert.LessOrEqual(start.startLifetime.constantMax, spores.Seconds, system.name);
            }
        }

        [Test]
        public void AcidPuddleStaysDark()
        {
            var data = AssetDatabase.LoadAssetAtPath<FeedbackData>(FeedbackPath);
            foreach (var renderer in data.AcidPuddlePrefab.GetComponentsInChildren<Renderer>())
            {
                var glow = renderer.sharedMaterial.GetColor("_EmissionColor");
                Assert.Less(glow.maxColorComponent, 1f, renderer.name);
            }
        }
    }
}
