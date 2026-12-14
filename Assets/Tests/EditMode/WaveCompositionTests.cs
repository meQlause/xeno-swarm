using System.Collections.Generic;
using ALS.Core;
using ALS.Enemies;
using NUnit.Framework;

namespace ALS.Tests.EditMode
{
    public class WaveCompositionTests
    {
        [Test]
        public void EarlyWavesOnlySpawnCrawlersAndSporelings()
        {
            var output = new List<StoryEnemyKind>();
            var random = new SweepRandom();
            for (var wave = 1; wave <= 2; wave++)
            {
                var tag = WaveComposition.PlanWave(wave, random, output);
                Assert.AreEqual(string.Empty, tag);
                Assert.IsNotEmpty(output);
                foreach (var kind in output)
                {
                    Assert.IsTrue(kind == StoryEnemyKind.Crawler || kind == StoryEnemyKind.Sporeling);
                }
            }
        }

        [Test]
        public void WaveThreeUnlocksSpitterAndBurrowerWithinCap()
        {
            var output = new List<StoryEnemyKind>();
            var tag = WaveComposition.PlanWave(3, new SweepRandom(), output);
            Assert.AreEqual("SWARM RUSH", tag);
            Assert.IsTrue(output.Contains(StoryEnemyKind.Spitter));
            Assert.IsTrue(output.Contains(StoryEnemyKind.Burrower));
            Assert.LessOrEqual(CountKind(output, StoryEnemyKind.Spitter), output.Count / 4);
        }

        [Test]
        public void WaveEightIncludesLateArchetypesAndCapsMimics()
        {
            var output = new List<StoryEnemyKind>();
            var tag = WaveComposition.PlanWave(8, new SweepRandom(), output);
            Assert.AreEqual(string.Empty, tag);
            Assert.IsTrue(output.Contains(StoryEnemyKind.Carapace));
            Assert.IsTrue(output.Contains(StoryEnemyKind.Stalker));
            Assert.IsTrue(output.Contains(StoryEnemyKind.Hollow));
            Assert.IsTrue(output.Contains(StoryEnemyKind.Mimic));
            Assert.LessOrEqual(CountKind(output, StoryEnemyKind.Mimic), 2);
            Assert.LessOrEqual(CountKind(output, StoryEnemyKind.Spitter), output.Count / 4);
        }

        [Test]
        public void ThemeWavesReturnExpectedTagsAndRespectAcidCap()
        {
            var output = new List<StoryEnemyKind>();
            var random = new SweepRandom();
            Assert.AreEqual("ACID BARRAGE", WaveComposition.PlanWave(7, random, output));
            Assert.LessOrEqual(CountKind(output, StoryEnemyKind.Spitter), (int)(output.Count * 0.30f));
            Assert.AreEqual("ARMORED PUSH", WaveComposition.PlanWave(11, random, output));
        }

        [Test]
        public void BossWavesHalveBudgetAndRotateAcrossAllSixBosses()
        {
            var normalWave = new List<StoryEnemyKind>();
            var bossWave = new List<StoryEnemyKind>();
            WaveComposition.PlanWave(4, new SweepRandom(), normalWave);
            var tag = WaveComposition.PlanWave(5, new SweepRandom(), bossWave);
            Assert.AreEqual(string.Empty, tag);
            Assert.Less(bossWave.Count, normalWave.Count);

            int[] expected = { 0, 1, 2, 3, 4, 5, 0 };
            for (var index = 0; index < expected.Length; index++)
            {
                var wave = (index + 1) * 5;
                Assert.AreEqual(expected[index], WaveComposition.BossIndexForWave(wave));
            }
        }

        private static int CountKind(List<StoryEnemyKind> items, StoryEnemyKind target)
        {
            var count = 0;
            for (var index = 0; index < items.Count; index++)
            {
                if (items[index] == target)
                {
                    count++;
                }
            }

            return count;
        }

        private sealed class SweepRandom : IRandomSource
        {
            private int _step;

            public float NextValue()
            {
                var value = (_step % 19) / 19f;
                _step += 7;
                return value;
            }
        }
    }
}
