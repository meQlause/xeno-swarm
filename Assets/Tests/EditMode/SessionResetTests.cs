using System.Reflection;
using ALS.Combat;
using ALS.Core;
using ALS.Enemies;
using ALS.Game;
using ALS.Progression;
using NUnit.Framework;
using UnityEngine;

namespace ALS.Tests.EditMode
{
    public class SessionResetTests
    {
        private const int HealthBonus = 20;
        private const int BaseHealth = 100;

        [Test]
        public void RestartLeavesGameOverOnly()
        {
            var machine = new GameStateMachine();
            Assert.IsFalse(machine.Restart());
            machine.TryEnter(GameState.GameOver);
            Assert.IsTrue(machine.Restart());
            Assert.AreEqual(GameState.Playing, machine.State);
        }

        [Test]
        public void RestartRaisesChanged()
        {
            var machine = new GameStateMachine();
            machine.TryEnter(GameState.GameOver);
            var seen = GameState.GameOver;
            machine.Changed += state => seen = state;
            machine.Restart();
            Assert.AreEqual(GameState.Playing, seen);
        }

        [Test]
        public void TrackerResetReturnsToLevelOneAndAnnounces()
        {
            var tracker = new ExperienceTracker(new LevelCurve(new LevelCurveSettings(5f, 1.3f)));
            tracker.Add(40);
            var announced = -1;
            tracker.ExperienceChanged += (_, level) => announced = level;
            tracker.Reset();
            Assert.AreEqual(1, tracker.Level);
            Assert.AreEqual(0f, tracker.Progress, 0.0001f);
            Assert.AreEqual(1, announced);
        }

        [Test]
        public void ClearedStacksOfferEverythingAgain()
        {
            var stacks = new UpgradeStacks();
            var definition = new UpgradeDefinition("pierce", Rarity.Common, 1);
            stacks.Take(definition);
            Assert.IsFalse(stacks.CanOffer(definition));
            stacks.Clear();
            Assert.IsTrue(stacks.CanOffer(definition));
        }

        [Test]
        public void QueueResetDropsOpenCardAndQueuedLevels()
        {
            var queue = new TeamLevelQueue();
            var clients = new[] { 7UL, 9UL };
            queue.AddLevel();
            queue.AddLevel();
            queue.TryOpen(clients, out _);
            queue.Reset();
            Assert.IsFalse(queue.TryOpen(clients, out _));
            queue.AddLevel();
            Assert.IsTrue(queue.TryOpen(clients, out var pickerId));
            Assert.AreEqual(7UL, pickerId);
        }

        [Test]
        public void StatsResetZeroesTheRun()
        {
            var stats = new SessionStats();
            stats.StartWave(4);
            stats.AddKill();
            stats.Tick(12f);
            stats.Reset();
            Assert.AreEqual(0, stats.Wave);
            Assert.AreEqual(0, stats.Kills);
            Assert.AreEqual(0f, stats.Seconds);
        }

        [Test]
        public void ClearingLogRevertsMaxHealthAndForgetsUpgrades()
        {
            var log = new TeamUpgradeLog(new[] { MakeHealthUpgrade() });
            var health = new Health(BaseHealth);
            log.Enroll(health);
            log.Record(0);
            health.SetMax(BaseHealth + HealthBonus, true);
            log.Clear();
            Assert.AreEqual(BaseHealth, health.Max);
            Assert.AreEqual(0, log.Taken.Count);
            Assert.AreEqual(1, log.Healths.Count);
        }

        [Test]
        public void DirectorResetStartsWaveOneAgain()
        {
            var settings = WaveTestSettings.Create(150, 5);
            var director = new WaveDirector(new WaveRules(settings), settings);
            for (var elapsed = 0f; elapsed < 30f; elapsed += 0.25f)
            {
                director.Tick(0.25f);
            }

            Assert.AreEqual(1, director.Wave);
            director.Reset();
            Assert.AreEqual(0, director.Wave);
            Assert.AreEqual(WaveState.Break, director.State);
            var started = 0;
            director.WaveStarted += (_, _) => started++;
            for (var elapsed = 0f; elapsed < 3.5f; elapsed += 0.25f)
            {
                director.Tick(0.25f);
            }

            Assert.AreEqual(1, started);
            Assert.AreEqual(1, director.Wave);
        }

        private static UpgradeData MakeHealthUpgrade()
        {
            var data = ScriptableObject.CreateInstance<UpgradeData>();
            SetField(data, "_effect", UpgradeEffect.MaxHealth);
            SetField(data, "_amount", (float)HealthBonus);
            return data;
        }

        private static void SetField(object target, string fieldName, object value)
        {
            target
                .GetType()
                .GetField(fieldName, BindingFlags.NonPublic | BindingFlags.Instance)
                .SetValue(target, value);
        }
    }
}
