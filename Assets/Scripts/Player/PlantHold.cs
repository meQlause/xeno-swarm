namespace ALS.Player
{
    public class PlantHold
    {
        private readonly float _holdSeconds;
        private float _held;

        public PlantHold(float holdSeconds)
        {
            _holdSeconds = holdSeconds;
        }

        public bool IsPlanted { get; private set; }

        public void Tick(float deltaTime, bool isDown, bool canPlant)
        {
            if (!isDown)
            {
                _held = 0f;
                IsPlanted = false;
                return;
            }

            _held += deltaTime;
            if (canPlant && _held >= _holdSeconds)
            {
                IsPlanted = true;
            }
        }
    }
}
