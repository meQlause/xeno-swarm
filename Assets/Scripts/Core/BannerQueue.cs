using System.Collections.Generic;

namespace ALS.Core
{
    public class BannerQueue
    {
        private const int Capacity = 3;

        private readonly Queue<BannerMessage> _waiting = new Queue<BannerMessage>();
        private BannerMessage _latest;
        private bool _isShowing;

        public bool HasWaiting => _waiting.Count > 0;

        public void Add(BannerMessage message)
        {
            if ((_isShowing || HasWaiting) && message.IsSameAs(_latest))
            {
                return;
            }

            if (_waiting.Count == Capacity)
            {
                _waiting.Dequeue();
            }

            _latest = message;
            _waiting.Enqueue(message);
        }

        public bool TryNext(out BannerMessage message)
        {
            _isShowing = _waiting.Count > 0;
            message = _isShowing ? _waiting.Dequeue() : default;
            return _isShowing;
        }
    }
}
