using ALS.Streaming;
using NUnit.Framework;

namespace ALS.Tests.EditMode
{
    public class StreamingPlanTests
    {
        [Test]
        public void WantedWindowIsBehindToAhead()
        {
            var plan = new StreamingPlan(1, 2);
            Assert.IsFalse(plan.IsWanted(0, 2));
            Assert.IsTrue(plan.IsWanted(1, 2));
            Assert.IsTrue(plan.IsWanted(2, 2));
            Assert.IsTrue(plan.IsWanted(4, 2));
            Assert.IsFalse(plan.IsWanted(5, 2));
        }

        [Test]
        public void PendingWorkCountsAreasToLoadAndToUnload()
        {
            var plan = new StreamingPlan(1, 1);
            var loaded = Loaded(0, 2);
            Assert.AreEqual(3, plan.CountPending(2, loaded));
            loaded[0] = false;
            loaded[1] = true;
            loaded[3] = true;
            Assert.AreEqual(0, plan.CountPending(2, loaded));
        }

        [Test]
        public void LoadsTheCurrentAreaFirst()
        {
            var plan = new StreamingPlan(1, 1);
            Assert.IsTrue(plan.TryNext(2, Loaded(), out var area, out var isLoad));
            Assert.AreEqual(2, area);
            Assert.IsTrue(isLoad);
        }

        [Test]
        public void UnloadsBeforeLoadingOnceTheCurrentAreaIsLoaded()
        {
            var plan = new StreamingPlan(1, 1);
            Assert.IsTrue(plan.TryNext(2, Loaded(0, 2), out var area, out var isLoad));
            Assert.AreEqual(0, area);
            Assert.IsFalse(isLoad);
        }

        [Test]
        public void LoadsAheadBeforeBehind()
        {
            var plan = new StreamingPlan(1, 1);
            Assert.IsTrue(plan.TryNext(2, Loaded(2), out var area, out var isLoad));
            Assert.AreEqual(3, area);
            Assert.IsTrue(isLoad);
        }

        [Test]
        public void NothingToDoWhenTheWindowIsLoaded()
        {
            var plan = new StreamingPlan(1, 1);
            Assert.IsFalse(plan.TryNext(2, Loaded(1, 2, 3), out _, out _));
        }

        [Test]
        public void NeverUnloadsTheCurrentArea()
        {
            var plan = new StreamingPlan(0, 0);
            Assert.IsFalse(plan.TryNext(4, Loaded(4), out _, out _));
            Assert.IsTrue(plan.TryNext(4, Loaded(3, 4), out var area, out var isLoad));
            Assert.AreEqual(3, area);
            Assert.IsFalse(isLoad);
        }

        [Test]
        public void WindowIsClippedAtTheChapterEnds()
        {
            var plan = new StreamingPlan(1, 1);
            Assert.IsFalse(plan.TryNext(0, Loaded(0, 1), out _, out _));
            Assert.IsFalse(plan.TryNext(4, Loaded(3, 4), out _, out _));
        }

        private static bool[] Loaded(params int[] areas)
        {
            var state = new bool[5];
            foreach (var area in areas)
            {
                state[area] = true;
            }

            return state;
        }
    }
}
