using System;
using ALS.Core;
using ALS.Enemies;
using NUnit.Framework;
using UnityEditor;

namespace ALS.Tests.EditMode
{
    public class StrikeLookTests
    {
        private const string CrawlerPath = "Assets/Data/Enemies/XenoCrawler.asset";
        private const string TitanPath = "Assets/Data/Enemies/BroodTitan.asset";
        private const int TitanLooks = 3;

        [Test]
        public void EveryAlienHasALookWithAStrikeAndASound()
        {
            var tuning = AssetDatabase.LoadAssetAtPath<EnemyData>(CrawlerPath).Aliens;
            foreach (StoryEnemyKind kind in Enum.GetValues(typeof(StoryEnemyKind)))
            {
                AssertComplete(tuning.StrikeOf(kind), kind.ToString());
            }
        }

        [TestCase("Assets/Data/Story/Ch3/Boss.asset")]
        [TestCase("Assets/Data/Story/Ch4/Boss.asset")]
        [TestCase("Assets/Data/Story/Ch5/Boss.asset")]
        [TestCase("Assets/Data/Story/Ch7/Boss.asset")]
        [TestCase("Assets/Data/Story/Ch8/Boss.asset")]
        public void EveryBossMoveHasALookAndMarksItsGround(string path)
        {
            var moves = AssetDatabase.LoadAssetAtPath<BossData>(path).Pattern.Moves;
            foreach (var move in moves)
            {
                AssertComplete(move.Look, path + " " + move.WindUp);
                var marksGround = move.Shape != BossShape.Volley && move.Shape != BossShape.Summon;
                Assert.AreEqual(marksGround, move.Look.Warning != null, path + " " + move.WindUp);
            }
        }

        [Test]
        public void TitanHasALookForEveryAttack()
        {
            var titan = AssetDatabase.LoadAssetAtPath<BossData>(TitanPath);
            for (var index = 0; index < TitanLooks; index++)
            {
                AssertComplete(titan.LookAt(index), index.ToString());
            }
        }

        private static void AssertComplete(StrikeLook look, string owner)
        {
            Assert.IsNotNull(look, owner);
            Assert.IsTrue(look.Strike != null || look.Wake != null, owner);
            Assert.AreNotEqual(StrikeSound.None, look.StrikeSound, owner);
        }
    }
}
