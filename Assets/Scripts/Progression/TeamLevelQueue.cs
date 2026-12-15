using System.Collections.Generic;

namespace ALS.Progression
{
    public class TeamLevelQueue
    {
        private int _queued;
        private int _opened;
        private bool _isOpen;
        private ulong _picker;

        public void AddLevel() => _queued++;

        public void Reset()
        {
            _queued = 0;
            _opened = 0;
            _isOpen = false;
            _picker = default;
        }

        public bool TryOpen(IReadOnlyList<ulong> clients, out ulong pickerId)
        {
            pickerId = default;
            if (_isOpen || _queued == 0 || clients.Count == 0)
            {
                return false;
            }

            _queued--;
            _isOpen = true;
            _picker = clients[_opened++ % clients.Count];
            pickerId = _picker;
            return true;
        }

        public bool TryPick(ulong senderId, int index, int offered)
        {
            if (!_isOpen || senderId != _picker || index < 0 || index >= offered)
            {
                return false;
            }

            _isOpen = false;
            return true;
        }

        public bool Release(ulong clientId)
        {
            if (!_isOpen || clientId != _picker)
            {
                return false;
            }

            _isOpen = false;
            _opened--;
            _queued++;
            return true;
        }
    }
}
