using System;

namespace ALS.Enemies
{
    public class EncounterRun
    {
        private readonly int _count;
        private readonly float _interval;
        private readonly float[] _schedule;
        private readonly float _duration;
        private float _timer;
        private float _elapsed;

        public EncounterRun(int count, float intervalSeconds, float[] schedule = null, float duration = 0f)
        {
            _schedule = schedule is { Length: > 0 } ? schedule : null;
            _count = _schedule?.Length ?? count;
            _interval = intervalSeconds;
            _duration = duration;
            _timer = intervalSeconds;
        }

        public int Spawned { get; private set; }

        public bool IsDone => Spawned >= _count;

        public bool IsCleared(int aliveCount)
        {
            return IsDone && aliveCount == 0 && _elapsed >= _duration;
        }

        public bool HasPassed(float seconds)
        {
            return seconds > 0f && _elapsed >= seconds;
        }

        public void SkipTo(float seconds)
        {
            _elapsed = seconds;
            while (_schedule != null && Spawned < _count && _schedule[Spawned] < seconds)
            {
                Spawned++;
            }
        }

        public int Advance(float deltaTime, int capacity = int.MaxValue)
        {
            _elapsed += deltaTime;
            if (_schedule != null)
            {
                return AdvanceSchedule(capacity);
            }

            _timer += deltaTime;
            var due = Math.Min(capacity, Math.Min((int)(_timer / _interval), _count - Spawned));
            _timer -= due * _interval;
            Spawned += due;
            return due;
        }

        private int AdvanceSchedule(int capacity)
        {
            var first = Spawned;
            while (Spawned < _count && Spawned - first < capacity && _schedule[Spawned] <= _elapsed)
            {
                Spawned++;
            }

            return Spawned - first;
        }
    }
}
