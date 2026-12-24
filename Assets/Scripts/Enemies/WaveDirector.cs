using System;
using System.Collections.Generic;

namespace ALS.Enemies
{
    public class WaveDirector
    {
        private readonly WaveRules _rules;
        private readonly LimitSettings _limits;
        private readonly Queue<PendingSpawn> _pending;
        private float _breakTimer;
        private float _clock;
        private float _slotTimer;
        private float _interval;
        private int _burrowCount;
        private int _nextBurrow;
        private int _toClaim;
        private int _remaining;
        private int _alive;

        public WaveDirector(WaveRules rules, WaveSettings settings)
        {
            _rules = rules;
            _limits = settings.Flow.Limits;
            _pending = new Queue<PendingSpawn>(_limits.AliveCap);
        }

        public event Action<int, bool> WaveStarted;

        public event Action<int> SpawnTelegraphed;

        public event Action<int> SpawnRequested;

        public event Action BossRequested;

        public event Action<int> WaveCleared;

        public int PlayerCount { get; set; } = 1;

        public WaveState State { get; private set; } = WaveState.Break;

        public int Wave { get; private set; }

        public int Remaining => _remaining;

        public float BreakLeft => State == WaveState.Break ? _limits.BreakSeconds - _breakTimer : 0f;

        public void Tick(float deltaTime)
        {
            if (State == WaveState.Break)
            {
                TickBreak(deltaTime);
                return;
            }

            _clock += deltaTime;
            _slotTimer += deltaTime;
            ReleaseDue();
            ClaimSlots();
            if (State == WaveState.Spawning && _toClaim == 0 && _pending.Count == 0)
            {
                State = WaveState.Clearing;
            }
        }

        public void Reset()
        {
            _pending.Clear();
            _breakTimer = 0f;
            _clock = 0f;
            _slotTimer = 0f;
            _toClaim = 0;
            _remaining = 0;
            _alive = 0;
            Wave = 0;
            State = WaveState.Break;
        }

        public void NotifyKilled()
        {
            if (State == WaveState.Break)
            {
                return;
            }

            _alive--;
            _remaining--;
            if (_remaining == 0)
            {
                State = WaveState.Break;
                _breakTimer = 0f;
                WaveCleared?.Invoke(Wave);
            }
        }

        public void AddEnemies(int count)
        {
            _alive += count;
            _remaining += count;
        }

        private void TickBreak(float deltaTime)
        {
            _breakTimer += deltaTime;
            if (_breakTimer >= _limits.BreakSeconds)
            {
                StartWave();
            }
        }

        private void StartWave()
        {
            Wave++;
            var isBoss = _rules.IsBossWave(Wave);
            _toClaim = _rules.CrawlerCount(Wave, PlayerCount);
            _remaining = _toClaim;
            _burrowCount = _rules.ActiveBurrows(Wave);
            _interval = 1f / _rules.SpawnRate(Wave);
            _slotTimer = 0f;
            _nextBurrow = 0;
            _clock = 0f;
            _alive = 0;
            State = WaveState.Spawning;
            WaveStarted?.Invoke(Wave, isBoss);
            if (isBoss)
            {
                _remaining++;
                _alive++;
                BossRequested?.Invoke();
            }
        }

        private void ReleaseDue()
        {
            while (_pending.Count > 0 && _pending.Peek().DueAt <= _clock)
            {
                var burrow = _pending.Dequeue().Burrow;
                SpawnRequested?.Invoke(burrow);
            }
        }

        private void ClaimSlots()
        {
            while (_toClaim > 0 && _alive < _limits.AliveCap && _slotTimer >= _interval)
            {
                Telegraph();
                _slotTimer -= _interval;
            }

            _slotTimer = Math.Min(_slotTimer, _interval);
        }

        private void Telegraph()
        {
            var burrow = _nextBurrow;
            _nextBurrow = (_nextBurrow + 1) % _burrowCount;
            _pending.Enqueue(new PendingSpawn(burrow, _clock + _limits.TelegraphSeconds));
            _toClaim--;
            _alive++;
            SpawnTelegraphed?.Invoke(burrow);
        }

        private readonly struct PendingSpawn
        {
            public PendingSpawn(int burrow, float dueAt)
            {
                Burrow = burrow;
                DueAt = dueAt;
            }

            public int Burrow { get; }

            public float DueAt { get; }
        }
    }
}
