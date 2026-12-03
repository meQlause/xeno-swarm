using System;
using ALS.Core;

namespace ALS.Audio
{
    public class VariationPicker
    {
        private readonly IRandomSource _random;
        private readonly int[] _last;

        public VariationPicker(IRandomSource random, int soundCount)
        {
            _random = random;
            _last = new int[soundCount];
            Array.Fill(_last, -1);
        }

        public int Pick(int soundId, int count)
        {
            if (count <= 1)
            {
                return 0;
            }

            var last = _last[soundId];
            var hasLast = last >= 0 && last < count;
            var span = hasLast ? count - 1 : count;
            var index = Math.Min((int)(_random.NextValue() * span), span - 1);
            if (hasLast && index >= last)
            {
                index++;
            }

            _last[soundId] = index;
            return index;
        }
    }
}
