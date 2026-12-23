using ALS.Game;
using NUnit.Framework;

namespace ALS.Tests.EditMode
{
    public class PursuitTests
    {
        private PursuitTuning _tuning;
        private PursuitPace _pace;
        private PursuitLunge _lunge;

        [SetUp]
        public void CreateRules()
        {
            _tuning = new PursuitTuning();
            _pace = new PursuitPace(_tuning);
            _lunge = new PursuitLunge(_tuning);
        }

        [Test]
        public void HunterIsSlowerThanTheRunnerUntilTheGapGrows()
        {
            Assert.AreEqual(5.5f, _pace.Speed(55f));
            Assert.AreEqual(6.2f, _pace.Speed(90f));
        }

        [Test]
        public void MistakeSpeedsTheHunterUpForTwoSeconds()
        {
            _pace.Provoke();
            _pace.Tick(1.9f);
            Assert.AreEqual(7.5f, _pace.Speed(40f));

            _pace.Tick(0.2f);

            Assert.AreEqual(5.5f, _pace.Speed(40f));
        }

        [Test]
        public void ThreeFailsSlowTheHunterQuietly()
        {
            _pace.Fail();
            _pace.Fail();
            Assert.AreEqual(5.5f, _pace.Speed(40f));

            _pace.Fail();

            Assert.AreEqual(4.95f, _pace.Speed(40f), 0.001f);
        }

        [Test]
        public void LungeTellsFirstAndLandsOnce()
        {
            Assert.IsFalse(_lunge.TryBegin(13f));
            Assert.IsTrue(_lunge.TryBegin(11f));
            Assert.IsFalse(_lunge.Tick(0.5f));
            Assert.IsTrue(_lunge.IsTelling);

            Assert.IsTrue(_lunge.Tick(0.2f));

            Assert.IsFalse(_lunge.Tick(0.2f));
        }

        [Test]
        public void LungeWaitsFifteenSecondsBeforeTheNext()
        {
            _lunge.TryBegin(11f);
            _lunge.Tick(14f);
            Assert.IsFalse(_lunge.TryBegin(5f));

            _lunge.Tick(1.1f);

            Assert.IsTrue(_lunge.TryBegin(5f));
        }
    }
}
