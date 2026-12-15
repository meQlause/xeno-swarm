namespace ALS.Enemies
{
    internal sealed class BossTelegraph
    {
        private float _remaining;

        internal void Start(float seconds) => _remaining = seconds;

        internal void Cancel() => _remaining = 0f;

        internal bool Tick(float deltaTime)
        {
            if (_remaining <= 0f)
            {
                return false;
            }

            _remaining -= deltaTime;
            return _remaining <= 0f;
        }
    }
}
