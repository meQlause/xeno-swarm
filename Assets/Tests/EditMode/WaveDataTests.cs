using ALS.Enemies;
using NUnit.Framework;
using UnityEngine;

namespace ALS.Tests.EditMode
{
    public class WaveDataTests
    {
        [Test]
        public void DefaultsMatchMechanicsNumbers()
        {
            var data = ScriptableObject.CreateInstance<WaveData>();
            var rules = new WaveRules(data.ToSettings());
            Object.DestroyImmediate(data);
            Assert.AreEqual(12, rules.CrawlerCount(1, 1));
            Assert.AreEqual(18, rules.CrawlerCount(1, 2));
            Assert.AreEqual(150, rules.AliveCap);
            Assert.AreEqual(4f, rules.SpawnRate(1), 0.0001f);
            Assert.AreEqual(23f, rules.CrawlerHp(2), 0.0001f);
            Assert.AreEqual(3.5f, rules.CrawlerSpeed(1), 0.0001f);
            Assert.AreEqual(3, rules.ActiveBurrows(2));
            Assert.IsTrue(rules.IsBossWave(5));
            Assert.AreEqual(1500f, rules.BossHp(5), 0.0001f);
        }
    }
}
