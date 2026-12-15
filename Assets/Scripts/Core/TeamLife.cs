using System.Collections.Generic;

namespace ALS.Core
{
    public class TeamLife
    {
        private readonly List<ulong> _ids = new List<ulong>();
        private readonly List<bool> _isDead = new List<bool>();

        public int Count => _ids.Count;

        public int AliveCount
        {
            get
            {
                var alive = 0;
                foreach (var isDead in _isDead)
                {
                    alive += isDead ? 0 : 1;
                }

                return alive;
            }
        }

        public bool IsWiped => _ids.Count > 0 && AliveCount == 0;

        public void Join(ulong id)
        {
            if (!_ids.Contains(id))
            {
                _ids.Add(id);
                _isDead.Add(false);
            }
        }

        public void Leave(ulong id)
        {
            var index = _ids.IndexOf(id);
            if (index >= 0)
            {
                _ids.RemoveAt(index);
                _isDead.RemoveAt(index);
            }
        }

        public bool IsDead(ulong id)
        {
            var index = _ids.IndexOf(id);
            return index >= 0 && _isDead[index];
        }

        public bool MarkDead(ulong id)
        {
            var index = _ids.IndexOf(id);
            if (index >= 0)
            {
                _isDead[index] = true;
            }

            return IsWiped;
        }

        public void ReviveAll(List<ulong> revived)
        {
            revived.Clear();
            for (var index = 0; index < _ids.Count; index++)
            {
                if (_isDead[index])
                {
                    _isDead[index] = false;
                    revived.Add(_ids[index]);
                }
            }
        }
    }
}
