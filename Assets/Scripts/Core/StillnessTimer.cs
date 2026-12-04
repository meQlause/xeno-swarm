namespace ALS.Core
{
    public class StillnessTimer
    {
        private readonly float _threshold;
        private float _seconds;

        public StillnessTimer(float threshold)
        {
            _threshold = threshold;
        }

        public bool IsStill => _seconds >= _threshold;

        public void Tick(float deltaTime, bool isMoving)
        {
            _seconds = isMoving ? 0f : _seconds + deltaTime;
        }
    }
}
