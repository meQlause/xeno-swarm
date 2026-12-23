namespace ALS.Game
{
    public sealed class PursuitPace
    {
        private readonly PursuitTuning _tuning;
        private float _provoked;
        private int _fails;

        public PursuitPace(PursuitTuning tuning)
        {
            _tuning = tuning;
        }

        public void Provoke() => _provoked = _tuning.ProvokedSeconds;

        public void Fail()
        {
            _fails++;
            _provoked = 0f;
        }

        public void Tick(float deltaTime) => _provoked -= deltaTime;

        public float Speed(float gap)
        {
            if (_provoked > 0f)
            {
                return _tuning.ProvokedSpeed;
            }

            if (gap > _tuning.FarGap)
            {
                return _tuning.FarSpeed;
            }

            return _fails >= _tuning.AssistAfterFails ? _tuning.BaseSpeed * _tuning.AssistScale : _tuning.BaseSpeed;
        }
    }
}
