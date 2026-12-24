namespace ALS.UI
{
    public class FreezeWatch
    {
        private const float GraceSeconds = 0.16f;

        private float _seconds;

        public bool IsFrozen => _seconds > GraceSeconds;

        public void Step(float deltaTime, float unscaledDeltaTime) =>
            _seconds = deltaTime > 0f ? 0f : _seconds + unscaledDeltaTime;
    }
}
