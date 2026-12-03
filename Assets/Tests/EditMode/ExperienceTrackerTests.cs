using System.Collections.Generic;
using ALS.Progression;
using NUnit.Framework;

namespace ALS.Tests.EditMode
{
    public class ExperienceTrackerTests
    {
        private ExperienceTracker _tracker;
        private List<(float, int)> _changes;
        private List<int> _levelUps;

        [SetUp]
        public void SetUp()
        {
            _tracker = new ExperienceTracker(new LevelCurve(new LevelCurveSettings(5f, 1.3f)));
            _changes = new List<(float, int)>();
            _levelUps = new List<int>();
            _tracker.ExperienceChanged += (progress, level) => _changes.Add((progress, level));
            _tracker.LeveledUp += _levelUps.Add;
        }

        [Test]
        public void StartsAtLevelOneWithNoProgress()
        {
            Assert.AreEqual(1, _tracker.Level);
            Assert.AreEqual(0f, _tracker.Progress, 0.0001f);
        }

        [Test]
        public void SmallGainRaisesProgressOnly()
        {
            _tracker.Add(4);
            Assert.AreEqual(1, _tracker.Level);
            Assert.AreEqual(0.8f, _tracker.Progress, 0.0001f);
            Assert.AreEqual(0.8f, _changes[0].Item1, 0.0001f);
            Assert.AreEqual(1, _changes[0].Item2);
            Assert.IsEmpty(_levelUps);
        }

        [Test]
        public void ExactGainLevelsUpWithZeroProgress()
        {
            _tracker.Add(5);
            Assert.AreEqual(2, _tracker.Level);
            Assert.AreEqual(0f, _tracker.Progress, 0.0001f);
            CollectionAssert.AreEqual(new[] { 2 }, _levelUps);
        }

        [Test]
        public void OverflowCarriesIntoNextLevel()
        {
            _tracker.Add(8);
            Assert.AreEqual(2, _tracker.Level);
            Assert.AreEqual(3f / 12f, _tracker.Progress, 0.0001f);
        }

        [Test]
        public void BigGainLevelsUpSeveralTimesAndRaisesOneChangeEvent()
        {
            _tracker.Add(41);
            Assert.AreEqual(4, _tracker.Level);
            Assert.AreEqual(0.1f, _tracker.Progress, 0.0001f);
            CollectionAssert.AreEqual(new[] { 2, 3, 4 }, _levelUps);
            Assert.AreEqual(1, _changes.Count);
            Assert.AreEqual(4, _changes[0].Item2);
        }

        [TestCase(0)]
        [TestCase(-3)]
        public void NonPositiveGainIsIgnored(int amount)
        {
            _tracker.Add(amount);
            Assert.AreEqual(1, _tracker.Level);
            Assert.IsEmpty(_changes);
        }
    }
}
