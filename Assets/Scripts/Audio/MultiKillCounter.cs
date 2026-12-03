using System;

namespace ALS.Audio
{
    public class MultiKillCounter
    {
        private readonly MultiKillSettings _settings;
        private readonly float[] _times;
        private int _next;
        private int _count;

        public MultiKillCounter(MultiKillSettings settings)
        {
            _settings = settings;
            _times = new float[settings.Kills];
        }

        public bool RegisterKill(float now)
        {
            _times[_next] = now;
            _next = (_next + 1) % _times.Length;
            _count = Math.Min(_count + 1, _times.Length);
            if (_count < _times.Length || now - _times[_next] > _settings.Window)
            {
                return false;
            }

            _count = 0;
            return true;
        }
    }
}
