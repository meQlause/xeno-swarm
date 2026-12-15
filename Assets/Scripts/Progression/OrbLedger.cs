using System;

namespace ALS.Progression
{
    public class OrbLedger
    {
        private readonly int[] _values;
        private readonly int[] _ages;
        private int _clock;

        public OrbLedger(int capacity)
        {
            _values = new int[capacity];
            _ages = new int[capacity];
        }

        public int Capacity => _values.Length;

        public bool IsActive(int slot)
        {
            return _values[slot] > 0;
        }

        public int Add(int value)
        {
            var slot = FindFree();
            if (slot < 0)
            {
                slot = FindOldest();
                value += _values[slot];
            }

            _values[slot] = value;
            _ages[slot] = ++_clock;
            return slot;
        }

        public void Clear()
        {
            Array.Clear(_values, 0, _values.Length);
            Array.Clear(_ages, 0, _ages.Length);
        }

        public int Remove(int slot)
        {
            var value = _values[slot];
            _values[slot] = 0;
            return value;
        }

        private int FindFree()
        {
            for (var slot = 0; slot < _values.Length; slot++)
            {
                if (_values[slot] == 0)
                {
                    return slot;
                }
            }

            return -1;
        }

        private int FindOldest()
        {
            var oldest = 0;
            for (var slot = 1; slot < _ages.Length; slot++)
            {
                if (_ages[slot] < _ages[oldest])
                {
                    oldest = slot;
                }
            }

            return oldest;
        }
    }
}
