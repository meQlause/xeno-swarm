using System.Collections.Generic;
using ALS.Enemies;
using NUnit.Framework;

namespace ALS.Tests.EditMode
{
    public class WaveDirectorTests
    {
        private const float Step = 0.25f;
        private readonly List<int> _burrows = new List<int>();
        private readonly List<float> _telegraphTimes = new List<float>();
        private readonly List<float> _requestTimes = new List<float>();
        private readonly List<int> _cleared = new List<int>();
        private WaveDirector _director;
        private float _now;
        private int _started;
        private int _bossCount;
        private bool _lastWasBoss;

        [SetUp]
        public void Reset()
        {
            _burrows.Clear();
            _telegraphTimes.Clear();
            _requestTimes.Clear();
            _cleared.Clear();
            _now = 0f;
            _started = 0;
            _bossCount = 0;
            _lastWasBoss = false;
        }

        [Test]
        public void BreakLastsThreeSecondsBeforeWaveStarts()
        {
            Create(150, 5);
            Run(2.5f);
            Assert.AreEqual(0, _started);
            Run(0.5f);
            Assert.AreEqual(1, _started);
            Assert.AreEqual(WaveState.Spawning, _director.State);
        }

        [Test]
        public void TwoPlayersSpawnHalfAgainAsManyCrawlers()
        {
            Create(150, 5);
            _director.PlayerCount = 2;
            Run(40f);
            Assert.AreEqual(18, _requestTimes.Count);
        }

        [Test]
        public void WaveSpawnsAllCrawlersThenClearsOnKills()
        {
            Create(150, 5);
            Run(30f);
            Assert.AreEqual(12, _requestTimes.Count);
            Assert.AreEqual(WaveState.Clearing, _director.State);
            KillAll(12);
            Assert.AreEqual(new[] { 1 }, _cleared);
            Assert.AreEqual(WaveState.Break, _director.State);
        }

        [Test]
        public void NextWaveStartsAfterBreak()
        {
            Create(150, 5);
            Run(30f);
            KillAll(12);
            Run(3f);
            Assert.AreEqual(2, _started);
            Assert.AreEqual(2, _director.Wave);
        }

        [Test]
        public void AliveCapBlocksSpawningUntilKills()
        {
            Create(3, 5);
            Run(30f);
            Assert.AreEqual(3, _requestTimes.Count);
            _director.NotifyKilled();
            Run(30f);
            Assert.AreEqual(4, _requestTimes.Count);
        }

        [Test]
        public void BossWaveRequestsBossOnceAndNeedsItKilled()
        {
            Create(150, 1);
            Run(30f);
            Assert.IsTrue(_lastWasBoss);
            Assert.AreEqual(1, _bossCount);
            Assert.AreEqual(6, _requestTimes.Count);
            KillAll(6);
            Assert.IsEmpty(_cleared);
            _director.NotifyKilled();
            Assert.AreEqual(new[] { 1 }, _cleared);
        }

        [Test]
        public void AddedEnemiesMustAlsoBeKilledBeforeWaveClears()
        {
            Create(150, 1);
            Run(30f);
            _director.AddEnemies(8);
            KillAll(14);
            Assert.IsEmpty(_cleared);
            KillAll(1);
            Assert.AreEqual(new[] { 1 }, _cleared);
        }

        [Test]
        public void BurrowsAreUsedRoundRobin()
        {
            Create(150, 5);
            Run(30f);
            Assert.AreEqual(new[] { 0, 1, 0, 1, 0, 1, 0, 1, 0, 1, 0, 1 }, _burrows);
        }

        [Test]
        public void TelegraphPrecedesSpawnByOneSecond()
        {
            Create(150, 5);
            Run(30f);
            Assert.AreEqual(12, _telegraphTimes.Count);
            for (var index = 0; index < _requestTimes.Count; index++)
            {
                Assert.AreEqual(1f, _requestTimes[index] - _telegraphTimes[index], 0.001f);
            }
        }

        [Test]
        public void SpawnsFollowTheWaveSpawnRate()
        {
            Create(150, 5);
            Run(3f + 1f + 0.5f);
            Assert.AreEqual(2, _requestTimes.Count);
        }

        [Test]
        public void ReportsTheBreakCountdownAndTheAliensLeft()
        {
            Create(150, 5);
            Assert.AreEqual(3f, _director.BreakLeft, 0.001f);
            Run(1f);
            Assert.AreEqual(2f, _director.BreakLeft, 0.001f);
            Run(2f);
            Assert.AreEqual(0f, _director.BreakLeft);
            Assert.AreEqual(12, _director.Remaining);
            _director.NotifyKilled();
            Assert.AreEqual(11, _director.Remaining);
        }

        [Test]
        public void KillsDuringBreakAreIgnored()
        {
            Create(150, 5);
            _director.NotifyKilled();
            Run(30f);
            KillAll(12);
            Assert.AreEqual(new[] { 1 }, _cleared);
        }

        private void Create(int aliveCap, int bossInterval)
        {
            var settings = WaveTestSettings.Create(aliveCap, bossInterval);
            _director = new WaveDirector(new WaveRules(settings), settings);
            _director.WaveStarted += OnWaveStarted;
            _director.SpawnTelegraphed += _ => _telegraphTimes.Add(_now);
            _director.SpawnRequested += OnSpawnRequested;
            _director.BossRequested += () => _bossCount++;
            _director.WaveCleared += _cleared.Add;
        }

        private void OnWaveStarted(int wave, bool isBoss)
        {
            _started++;
            _lastWasBoss = isBoss;
        }

        private void OnSpawnRequested(int burrow)
        {
            _burrows.Add(burrow);
            _requestTimes.Add(_now);
        }

        private void Run(float seconds)
        {
            for (var elapsed = 0f; elapsed < seconds; elapsed += Step)
            {
                _now += Step;
                _director.Tick(Step);
            }
        }

        private void KillAll(int count)
        {
            for (var index = 0; index < count; index++)
            {
                _director.NotifyKilled();
            }
        }
    }
}
