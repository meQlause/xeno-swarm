namespace ALS.Map
{
    public class DamageTicker
    {
        private readonly float _interval;
        private float _elapsed;

        public DamageTicker(float interval)
        {
            _interval = interval;
        }

        public int Advance(float deltaTime)
        {
            if (_interval <= 0f)
            {
                return 0;
            }

            _elapsed += deltaTime;
            var ticks = (int)(_elapsed / _interval);
            _elapsed -= ticks * _interval;
            return ticks;
        }
    }
}
