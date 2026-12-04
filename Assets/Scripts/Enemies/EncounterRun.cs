using System;

namespace ALS.Enemies
{
    public class EncounterRun
    {
        private readonly int _count;
        private readonly float _interval;
        private float _timer;

        public EncounterRun(int count, float intervalSeconds)
        {
            _count = count;
            _interval = intervalSeconds;
            _timer = intervalSeconds;
        }

        public int Spawned { get; private set; }

        public bool IsDone => Spawned >= _count;

        public bool IsCleared(int aliveCount)
        {
            return IsDone && aliveCount == 0;
        }

        public int Advance(float deltaTime)
        {
            _timer += deltaTime;
            var due = Math.Min((int)(_timer / _interval), _count - Spawned);
            _timer -= due * _interval;
            Spawned += due;
            return due;
        }
    }
}
