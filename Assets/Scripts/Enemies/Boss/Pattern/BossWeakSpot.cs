using UnityEngine;

namespace ALS.Enemies
{
    public sealed class BossWeakSpot
    {
        private readonly BossWeakSpotData _data;
        private readonly FacingArmor _armor;
        private float _openTimer;
        private float _breatheTimer;
        private bool _isArmored;

        public BossWeakSpot(BossWeakSpotData data)
        {
            _data = data;
            _armor = new FacingArmor(data.Armor);
            _isArmored = data.HasArmor;
            _breatheTimer = data.BreatheInterval;
        }

        public bool IsOpen => _openTimer > 0f;

        public float OpenLeft => _openTimer;

        public void Open(float seconds) => _openTimer = Mathf.Max(_openTimer, seconds);

        public void EnterPhase(int phase) => _isArmored &= phase < _data.ArmorBreaksAtPhase;

        public void Tick(float deltaTime)
        {
            _openTimer -= deltaTime;
            if (_data.BreatheInterval <= 0f)
            {
                return;
            }

            _breatheTimer -= deltaTime;
            if (_breatheTimer <= 0f)
            {
                _breatheTimer += _data.BreatheInterval;
                Open(_data.BreatheSeconds);
            }
        }

        public float Scale(Vector3 facing, Vector3 hitDirection)
        {
            if (IsOpen)
            {
                return _data.OpenScale;
            }

            return _isArmored ? _armor.Scale(facing, hitDirection) : _data.ClosedScale;
        }
    }
}
