using ALS.Core;
using ALS.Feedback;
using NUnit.Framework;

namespace ALS.Tests.EditMode
{
    public class HitstopTests
    {
        private TimeScaleController _scale;
        private Hitstop _hitstop;

        [SetUp]
        public void SetUp()
        {
            _scale = new TimeScaleController();
            _hitstop = new Hitstop(_scale, 0f);
        }

        [Test]
        public void Request_StopsTimeUntilDurationElapses()
        {
            _hitstop.Request(0.1f);
            Assert.AreEqual(0f, _scale.Current);
            _hitstop.Tick(0.06f);
            Assert.AreEqual(0f, _scale.Current);
            _hitstop.Tick(0.05f);
            Assert.AreEqual(1f, _scale.Current);
        }

        [Test]
        public void Request_WhileActive_ExtendsToLongerDuration()
        {
            _hitstop.Request(0.1f);
            _hitstop.Tick(0.05f);
            _hitstop.Request(0.1f);
            _hitstop.Tick(0.07f);
            Assert.AreEqual(0f, _scale.Current);
            _hitstop.Tick(0.04f);
            Assert.AreEqual(1f, _scale.Current);
        }

        [Test]
        public void Request_ShorterThanRemaining_NeverShortens()
        {
            _hitstop.Request(0.1f);
            _hitstop.Request(0.02f);
            _hitstop.Tick(0.05f);
            Assert.IsTrue(_hitstop.IsActive);
            Assert.AreEqual(0f, _scale.Current);
        }

        [Test]
        public void Tick_WhenIdle_LeavesScaleAlone()
        {
            _hitstop.Tick(1f);
            Assert.AreEqual(1f, _scale.Current);
            Assert.IsFalse(_hitstop.IsActive);
        }

        [Test]
        public void Release_KeepsOtherSourcesHolding()
        {
            _scale.Request(TimeScaleSource.Pause, 0f);
            _hitstop.Request(0.05f);
            _hitstop.Tick(0.06f);
            Assert.AreEqual(0f, _scale.Current);
        }
    }
}
