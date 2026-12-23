using System.Collections.Generic;
using ALS.Enemies;
using NUnit.Framework;
using UnityEngine;

namespace ALS.Tests.EditMode
{
    public class BossPatternBrainTests
    {
        private const float Step = 0.1f;
        private const string Slam =
            "{\"_windUp\":6,\"_telegraphSeconds\":1,\"_strikeSeconds\":0.2,"
            + "\"_recoverySeconds\":0.5,\"_cooldownSeconds\":4}";
        private const string LateLash =
            "{\"_windUp\":11,\"_fromHealth\":0.5,\"_telegraphSeconds\":1,\"_strikeSeconds\":0.2,"
            + "\"_recoverySeconds\":0.5,\"_cooldownSeconds\":4}";
        private const string CloseGrab = "{\"_windUp\":12,\"_range\":3,\"_cooldownSeconds\":4}";
        private const string Dash = "{\"_windUp\":7,\"_strike\":8,\"_shape\":7,\"_reach\":30,\"_speed\":15}";

        private readonly List<string> _log = new List<string>();

        [Test]
        public void MoveRunsThroughTelegraphStrikeAndRecovery()
        {
            var brain = Create(Slam);
            Run(brain, 0.5f, 5f, 1f);
            Assert.AreEqual(BossStage.Telegraph, brain.Stage);
            Assert.AreEqual(BossAttack.Slam, brain.Attack);
            Assert.IsFalse(brain.IsMoving);

            Run(brain, 2f, 5f, 1f);

            CollectionAssert.AreEqual(new[] { "tell", "strike", "settle" }, _log);
            Assert.IsTrue(brain.IsMoving);
        }

        [Test]
        public void MoveWaitsForItsCooldown()
        {
            var brain = Create(Slam);
            Run(brain, 3.8f, 5f, 1f);
            Assert.AreEqual(3, _log.Count);

            Run(brain, 0.5f, 5f, 1f);

            Assert.AreEqual(4, _log.Count);
        }

        [Test]
        public void MovesTakeTurnsInsteadOfRepeatingTheFirst()
        {
            var brain = Create(Slam, LateLash);
            Run(brain, 0.2f, 5f, 0.4f);
            Assert.AreEqual(BossAttack.Slam, brain.Attack);

            Run(brain, 2.8f, 5f, 0.4f);

            Assert.AreEqual(BossAttack.Lash, brain.Attack);
        }

        [Test]
        public void MoveOutsideItsPhaseOrRangeIsSkipped()
        {
            var brain = Create(LateLash, CloseGrab);
            Run(brain, 2f, 5f, 1f);
            Assert.IsEmpty(_log);

            Run(brain, 0.2f, 2f, 1f);

            Assert.AreEqual(BossAttack.Grab, brain.Attack);
        }

        [Test]
        public void DashStrikeLastsAsLongAsItsReachNeeds()
        {
            var brain = Create(Dash);
            Run(brain, 1.4f, 5f, 1f);
            Assert.AreEqual(BossAttack.Surge, brain.Attack);

            Run(brain, 1.5f, 5f, 1f);
            Assert.AreEqual(BossStage.Strike, brain.Stage);

            Run(brain, 0.5f, 5f, 1f);
            Assert.AreEqual(BossStage.Recovery, brain.Stage);
        }

        [Test]
        public void StaggerCancelsTheMoveInProgress()
        {
            var brain = Create(Slam);
            Run(brain, 0.5f, 5f, 1f);
            brain.Stagger(BossAttack.Break, 2f);
            Assert.AreEqual(BossAttack.Break, brain.Attack);

            Run(brain, 1.8f, 5f, 1f);

            CollectionAssert.AreEqual(new[] { "tell" }, _log);
            Assert.AreEqual(BossStage.Recovery, brain.Stage);
        }

        [Test]
        public void StoppedBrainStartsNothing()
        {
            var brain = Create(Slam);
            brain.Stop();
            Run(brain, 5f, 5f, 1f);

            Assert.IsEmpty(_log);
            Assert.IsFalse(brain.IsMoving);
        }

        private static void Run(BossPatternBrain brain, float seconds, float distance, float healthShare)
        {
            for (var time = Step * 0.5f; time < seconds; time += Step)
            {
                brain.Tick(Step, distance, healthShare);
            }
        }

        private BossPatternBrain Create(params string[] moves)
        {
            _log.Clear();
            var parsed = System.Array.ConvertAll(moves, JsonUtility.FromJson<BossMove>);
            var brain = new BossPatternBrain(parsed, 1f);
            brain.Telegraphed += _ => _log.Add("tell");
            brain.Struck += _ => _log.Add("strike");
            brain.Settled += _ => _log.Add("settle");
            return brain;
        }
    }
}
