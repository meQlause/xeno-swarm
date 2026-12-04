using System;

namespace ALS.Weapons
{
    public class BurnLedger<TTarget>
        where TTarget : class
    {
        private readonly TTarget[] _targets;
        private readonly float[] _remaining;
        private readonly float[] _untilTick;
        private readonly float _tickSeconds;
        private int _count;

        public BurnLedger(int capacity, float tickSeconds)
        {
            _targets = new TTarget[capacity];
            _remaining = new float[capacity];
            _untilTick = new float[capacity];
            _tickSeconds = tickSeconds;
        }

        public int Count => _count;

        public void Ignite(TTarget target, float seconds)
        {
            var slot = Array.IndexOf(_targets, target, 0, _count);
            if (slot < 0 && _count == _targets.Length)
            {
                return;
            }

            if (slot < 0)
            {
                slot = _count++;
                _targets[slot] = target;
                _untilTick[slot] = _tickSeconds;
            }

            _remaining[slot] = seconds;
        }

        public void Tick(float deltaTime, Func<TTarget, bool> onTick)
        {
            for (var index = _count - 1; index >= 0; index--)
            {
                _remaining[index] -= deltaTime;
                _untilTick[index] -= deltaTime;
                var isAlive = _remaining[index] > 0f;
                if (isAlive && _untilTick[index] <= 0f)
                {
                    _untilTick[index] += _tickSeconds;
                    isAlive = onTick(_targets[index]);
                }

                if (!isAlive)
                {
                    Remove(index);
                }
            }
        }

        private void Remove(int index)
        {
            _count--;
            _targets[index] = _targets[_count];
            _remaining[index] = _remaining[_count];
            _untilTick[index] = _untilTick[_count];
            _targets[_count] = null;
        }
    }
}
