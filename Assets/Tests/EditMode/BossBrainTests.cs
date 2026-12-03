using System.Collections.Generic;
using ALS.Enemies;
using NUnit.Framework;

namespace ALS.Tests.EditMode
{
    public class BossBrainTests
    {
        private const float Far = 20f;
        private const float Near = 3f;
        private const float Step = 0.05f;
        private BossBrain _brain;
        private List<string> _events;

        [SetUp]
        public void SetUp()
        {
            _brain = new BossBrain(BossSettings.Default);
            _events = new List<string>();
            _brain.StompTelegraphed += () => _events.Add("telegraph");
            _brain.Stomped += () => _events.Add("stomp");
            _brain.Spat += () => _events.Add("spit");
            _brain.Spawned += () => _events.Add("spawn");
        }

        [Test]
        public void StartsWithRoarAndDoesNotMove()
        {
            Assert.AreEqual(BossAttack.Roar, _brain.CurrentAttack);
            Assert.IsFalse(_brain.IsMoving);
        }

        [Test]
        public void RoarBlocksStompEvenWhenPlayerIsNear()
        {
            Advance(1.4f, Near);
            Assert.AreEqual(BossAttack.Roar, _brain.CurrentAttack);
            Assert.IsEmpty(_events);
        }

        [Test]
        public void RoarEndsAfterOneAndHalfSecondsAndBossMoves()
        {
            Advance(1.7f, Far);
            Assert.AreEqual(BossAttack.None, _brain.CurrentAttack);
            Assert.IsTrue(_brain.IsMoving);
        }

        [Test]
        public void NearPlayerTriggersTelegraphThenStomp()
        {
            Advance(1.7f, Near);
            Assert.AreEqual(new[] { "telegraph" }, _events);
            Assert.AreEqual(BossAttack.Stomp, _brain.CurrentAttack);
            Advance(0.6f, Near);
            Assert.AreEqual(new[] { "telegraph" }, _events);
            Advance(0.3f, Near);
            Assert.AreEqual(new[] { "telegraph", "stomp" }, _events);
        }

        [Test]
        public void StompCoolsDownBeforeNextTelegraph()
        {
            Advance(3.5f, Near);
            Advance(0.8f, Near);
            Assert.AreEqual(1, Count("telegraph"));
            Advance(1.2f, Near);
            Assert.AreEqual(2, Count("telegraph"));
        }

        [Test]
        public void FarPlayerGetsSpitThenSpawnEveryThreeSeconds()
        {
            Advance(4.7f, Far);
            Assert.AreEqual(new[] { "spit" }, _events);
            Advance(3f, Far);
            Assert.AreEqual(new[] { "spit", "spawn" }, _events);
            Advance(3f, Far);
            Assert.AreEqual(new[] { "spit", "spawn", "spit" }, _events);
        }

        [Test]
        public void BossDoesNotMoveWhileSpitting()
        {
            Advance(4.7f, Far);
            Assert.AreEqual(BossAttack.Spit, _brain.CurrentAttack);
            Assert.IsFalse(_brain.IsMoving);
            Advance(0.8f, Far);
            Assert.IsTrue(_brain.IsMoving);
        }

        [Test]
        public void NoSecondAttackStartsWhileOneIsPlaying()
        {
            Advance(1.7f, Near);
            Advance(0.5f, Far);
            Assert.AreEqual(BossAttack.Stomp, _brain.CurrentAttack);
            Assert.AreEqual(new[] { "telegraph" }, _events);
        }

        [Test]
        public void StopSilencesEveryEvent()
        {
            _brain.Stop();
            Advance(10f, Near);
            Advance(10f, Far);
            Assert.IsEmpty(_events);
            Assert.AreEqual(BossAttack.None, _brain.CurrentAttack);
            Assert.IsFalse(_brain.IsMoving);
        }

        private void Advance(float seconds, float distance)
        {
            for (var elapsed = 0f; elapsed < seconds - 0.001f; elapsed += Step)
            {
                _brain.Tick(Step, distance);
            }
        }

        private int Count(string name)
        {
            return _events.FindAll(entry => entry == name).Count;
        }
    }
}
