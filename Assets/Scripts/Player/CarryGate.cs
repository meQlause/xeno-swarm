namespace ALS.Player
{
    public class CarryGate
    {
        private readonly RunData _data;
        private float _calmSeconds;
        private float _stillSeconds;

        public CarryGate(RunData data)
        {
            _data = data;
            _calmSeconds = data.ReturnSeconds;
        }

        public bool IsCarrying { get; private set; }

        public void Step(RunState state, float deltaTime)
        {
            var isNeeded = state.IsAiming || state.IsBusy;
            var isMoving = state.LocalVelocity.magnitude >= _data.MinimumSpeed;
            _calmSeconds = isNeeded ? 0f : _calmSeconds + deltaTime;
            _stillSeconds = isMoving ? 0f : _stillSeconds + deltaTime;
            if (isNeeded || _stillSeconds >= _data.RestSeconds)
            {
                IsCarrying = false;
                return;
            }

            IsCarrying |= isMoving && _calmSeconds >= _data.ReturnSeconds;
        }
    }
}
