namespace ALS.Critters
{
    public class FleeTimer
    {
        private readonly float _calmSeconds;
        private float _remaining;

        public FleeTimer(float calmSeconds)
        {
            _calmSeconds = calmSeconds;
        }

        public bool IsFleeing => _remaining > 0f;

        public void Tick(float deltaTime, bool threatened)
        {
            _remaining = threatened ? _calmSeconds : _remaining - deltaTime;
        }
    }
}
