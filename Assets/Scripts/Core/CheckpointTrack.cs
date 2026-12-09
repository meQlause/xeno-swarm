using System;
using System.Collections.Generic;

namespace ALS.Core
{
    public class CheckpointTrack
    {
        private readonly IReadOnlyList<string> _ids;
        private readonly HashSet<string> _reached = new HashSet<string>();
        private int _furthest = -1;

        public CheckpointTrack(IReadOnlyList<string> ids)
        {
            _ids = ids;
        }

        public string Current => _furthest < 0 ? null : _ids[_furthest];

        public bool IsReached(string id) => _reached.Contains(id);

        public bool TryReach(string id)
        {
            var index = IndexOf(id);
            if (index < 0 || !_reached.Add(id))
            {
                return false;
            }

            _furthest = Math.Max(_furthest, index);
            return true;
        }

        public void Restore(string id)
        {
            var index = IndexOf(id);
            for (var position = 0; position <= index; position++)
            {
                TryReach(_ids[position]);
            }
        }

        private int IndexOf(string id)
        {
            for (var index = 0; index < _ids.Count; index++)
            {
                if (_ids[index] == id)
                {
                    return index;
                }
            }

            return -1;
        }
    }
}
