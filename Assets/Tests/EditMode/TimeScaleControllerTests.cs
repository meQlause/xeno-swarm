using System.Collections.Generic;
using ALS.Core;
using NUnit.Framework;

namespace ALS.Tests.EditMode
{
    public class TimeScaleControllerTests
    {
        private TimeScaleController _controller;
        private List<float> _seen;

        [SetUp]
        public void SetUp()
        {
            _controller = new TimeScaleController();
            _seen = new List<float>();
            _controller.Changed += _seen.Add;
        }

        [Test]
        public void DefaultsToOne()
        {
            Assert.AreEqual(1f, _controller.Current);
        }

        [Test]
        public void RequestSetsCurrent()
        {
            _controller.Request(TimeScaleSource.Pause, 0f);
            Assert.AreEqual(0f, _controller.Current);
        }

        [Test]
        public void LowestRequestWins()
        {
            _controller.Request(TimeScaleSource.Hitstop, 0.5f);
            _controller.Request(TimeScaleSource.LevelUp, 0.1f);
            Assert.AreEqual(0.1f, _controller.Current);
        }

        [Test]
        public void ReleaseRestoresNextLowest()
        {
            _controller.Request(TimeScaleSource.Hitstop, 0.5f);
            _controller.Request(TimeScaleSource.Pause, 0f);
            _controller.Release(TimeScaleSource.Pause);
            Assert.AreEqual(0.5f, _controller.Current);
            _controller.Release(TimeScaleSource.Hitstop);
            Assert.AreEqual(1f, _controller.Current);
        }

        [Test]
        public void ChangedRaisedWithNewValue()
        {
            _controller.Request(TimeScaleSource.Pause, 0f);
            _controller.Release(TimeScaleSource.Pause);
            CollectionAssert.AreEqual(new[] { 0f, 1f }, _seen);
        }

        [Test]
        public void NoEventWhenValueUnchanged()
        {
            _controller.Request(TimeScaleSource.Pause, 0f);
            _controller.Request(TimeScaleSource.Hitstop, 0.5f);
            _controller.Release(TimeScaleSource.LevelUp);
            _controller.Request(TimeScaleSource.Pause, 0f);
            Assert.AreEqual(1, _seen.Count);
        }
    }
}
