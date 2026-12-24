using ALS.Core;
using ALS.Streaming;
using NUnit.Framework;

namespace ALS.Tests.EditMode
{
    public class LoadingRulesTests
    {
        [TestCase(0f, 0f)]
        [TestCase(0.45f, 0.5f)]
        [TestCase(0.9f, 1f)]
        [TestCase(1f, 1f)]
        public void ASceneIsFullyLoadedWhenOnlyItsActivationIsLeft(float operation, float expected)
        {
            Assert.AreEqual(expected, LoadingRules.Real(operation), 0.001f);
        }

        [Test]
        public void TheShownShareNeverPassesTheRealOneAndNeverRunsBack()
        {
            Assert.AreEqual(0.3f, LoadingRules.Advance(0.2f, 0.3f, 10f), 0.001f);
            Assert.AreEqual(0.5f, LoadingRules.Advance(0.5f, 0.3f, 10f), 0.001f);
            Assert.Less(LoadingRules.Advance(0f, 1f, 0.1f), 1f);
        }

        [TestCase(0f, 0)]
        [TestCase(0.499f, 49)]
        [TestCase(1f, 100)]
        public void PercentShowsHundredOnlyWhenDone(float shown, int expected)
        {
            Assert.AreEqual(expected, LoadingRules.Percent(shown));
        }

        [TestCase(0, 0, 0f, 1f)]
        [TestCase(4, 4, 0f, 0f)]
        [TestCase(4, 2, 0f, 0.5f)]
        [TestCase(4, 2, 0.5f, 0.625f)]
        [TestCase(4, 0, 0f, 1f)]
        public void AreaWorkCountsTheOneInProgressToo(int total, int pending, float current, float expected)
        {
            Assert.AreEqual(expected, WorkProgress.Done(total, pending, current), 0.001f);
        }

        [TestCase("Ch2_WhisperingCanyon", "CHAPTER 2: WHISPERING CANYON")]
        [TestCase("Ch1_Wreck", "CHAPTER 1: WRECK")]
        [TestCase("CrashSite", "CRASH SITE")]
        [TestCase("MainMenu", "MAIN MENU")]
        public void SceneNamesReadAsTitles(string scene, string expected)
        {
            Assert.AreEqual(expected, SceneTitles.For(scene));
        }
    }
}
