using System;

namespace ALS.Streaming
{
    public sealed class StreamingPlan
    {
        private readonly int _behind;
        private readonly int _ahead;

        public StreamingPlan(int behind, int ahead)
        {
            _behind = behind;
            _ahead = ahead;
        }

        public bool IsWanted(int area, int current)
        {
            return area >= current - _behind && area <= current + _ahead;
        }

        public bool TryNext(int current, bool[] loaded, out int area, out bool isLoad)
        {
            isLoad = true;
            area = current;
            if (!loaded[current])
            {
                return true;
            }

            isLoad = false;
            if (TryFindUnwanted(current, loaded, out area))
            {
                return true;
            }

            isLoad = true;
            return TryFindMissing(current, loaded, out area);
        }

        public int CountPending(int current, bool[] loaded)
        {
            var pending = 0;
            for (var area = 0; area < loaded.Length; area++)
            {
                if (loaded[area] != IsWanted(area, current))
                {
                    pending++;
                }
            }

            return pending;
        }

        private bool TryFindUnwanted(int current, bool[] loaded, out int area)
        {
            for (area = 0; area < loaded.Length; area++)
            {
                if (loaded[area] && !IsWanted(area, current))
                {
                    return true;
                }
            }

            return false;
        }

        private bool TryFindMissing(int current, bool[] loaded, out int area)
        {
            var reach = Math.Max(_behind, _ahead);
            for (var distance = 1; distance <= reach; distance++)
            {
                area = current + distance;
                if (distance <= _ahead && area < loaded.Length && !loaded[area])
                {
                    return true;
                }

                area = current - distance;
                if (distance <= _behind && area >= 0 && !loaded[area])
                {
                    return true;
                }
            }

            area = -1;
            return false;
        }
    }
}
