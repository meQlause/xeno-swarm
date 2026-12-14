using System.Collections.Generic;

namespace ALS.Core
{
    public static class MapFlood
    {
        public static bool[] Reachable(bool[] isOpen, int width, IEnumerable<int> seeds)
        {
            var isReached = new bool[isOpen.Length];
            var pending = new Stack<int>(seeds);
            while (pending.Count > 0)
            {
                var index = pending.Pop();
                if (index < 0 || index >= isOpen.Length || !isOpen[index] || isReached[index])
                {
                    continue;
                }

                isReached[index] = true;
                pending.Push(index - width);
                pending.Push(index + width);
                pending.Push(index % width > 0 ? index - 1 : -1);
                pending.Push(index % width < width - 1 ? index + 1 : -1);
            }

            return isReached;
        }
    }
}
