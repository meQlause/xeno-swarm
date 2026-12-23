using ALS.Enemies;
using NUnit.Framework;
using UnityEngine;

namespace ALS.Tests.EditMode
{
    public class HollowHuntTests
    {
        private static readonly Vector3 _noise = new Vector3(5f, 0f, 2f);
        private HollowHunt _hunt;
        private int _shrieks;

        [SetUp]
        public void Create()
        {
            _shrieks = 0;
            _hunt = new HollowHunt(new HearingTuning());
            _hunt.Shrieked += () => _shrieks++;
        }

        [Test]
        public void SilenceKeepsItOnPatrol()
        {
            _hunt.Tick(30f, false, default);
            Assert.AreEqual(HollowMood.Patrol, _hunt.Mood);
        }

        [Test]
        public void OneNoiseLeadsToAnInvestigationThenASearch()
        {
            _hunt.Tick(0.1f, true, _noise);
            Assert.AreEqual(HollowMood.Alerted, _hunt.Mood);
            _hunt.Tick(1.1f, false, default);
            Assert.AreEqual(HollowMood.Investigate, _hunt.Mood);
            Assert.AreEqual(_noise, _hunt.Goal);
            _hunt.Tick(6.1f, false, default);
            Assert.AreEqual(HollowMood.Search, _hunt.Mood);
            _hunt.Tick(8.1f, false, default);
            Assert.AreEqual(HollowMood.Patrol, _hunt.Mood);
            Assert.AreEqual(0, _shrieks);
        }

        [Test]
        public void ASecondNoiseStartsTheHuntWithOneShriek()
        {
            _hunt.Tick(0.1f, true, _noise);
            _hunt.Tick(0.5f, true, _noise);
            Assert.AreEqual(HollowMood.Alerted, _hunt.Mood);
            _hunt.Tick(0.6f, true, _noise);
            Assert.AreEqual(HollowMood.Hunt, _hunt.Mood);
            _hunt.Tick(0.1f, true, _noise);
            Assert.AreEqual(1, _shrieks);
        }

        [Test]
        public void LosesASilentPlayerAfterFiveSeconds()
        {
            _hunt.Touch(_noise);
            _hunt.Tick(4.9f, false, default);
            Assert.AreEqual(HollowMood.Hunt, _hunt.Mood);
            _hunt.Tick(0.2f, false, default);
            Assert.AreEqual(HollowMood.Search, _hunt.Mood);
        }
    }
}
