namespace ALS.Net
{
    public class PuppetAim
    {
        private readonly float _angle;
        private readonly float _confirmSeconds;
        private readonly float _shotSeconds;
        private float _turnedSeconds;
        private float _shotLeft;

        public PuppetAim(NetAvatarData data)
        {
            _angle = data.AimAngle;
            _confirmSeconds = data.AimConfirmSeconds;
            _shotSeconds = data.ShotAimSeconds;
        }

        public bool IsAiming => _shotLeft > 0f || _turnedSeconds >= _confirmSeconds;

        public void Shoot() => _shotLeft = _shotSeconds;

        public void Step(float travelAngle, float deltaTime)
        {
            _shotLeft -= deltaTime;
            _turnedSeconds = travelAngle > _angle ? _turnedSeconds + deltaTime : 0f;
        }
    }
}
