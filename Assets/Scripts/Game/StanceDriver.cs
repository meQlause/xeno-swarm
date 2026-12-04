using ALS.Core;

namespace ALS.Game
{
    public class StanceDriver
    {
        private readonly SkillRig _rig;
        private readonly SkillTuning _tuning;
        private readonly StanceCalculator _calculator;
        private readonly StillnessTimer _still;
        private readonly ShotCharges _shots = new ShotCharges();
        private bool _isMoving;

        public StanceDriver(SkillRig rig, SkillTuning tuning)
        {
            _rig = rig;
            _tuning = tuning;
            _calculator = new StanceCalculator(rig.Stats, tuning);
            _still = new StillnessTimer(tuning.BraceSeconds);
        }

        public void Bind()
        {
            _rig.Scene.Dodge.Landed += _ => GrantShots();
            _rig.Scene.Dodge.PlantChanged += _ => Refresh();
            _rig.Scene.Weapon.Fired += OnFired;
        }

        public void Tick(float deltaTime)
        {
            var speed = _tuning.MovingSpeed;
            _isMoving = _rig.Scene.Player.Velocity.sqrMagnitude > speed * speed;
            _still.Tick(deltaTime, _isMoving);
            Refresh();
        }

        private void GrantShots()
        {
            if (_rig.Stats.IsActive(UpgradeEffect.BulletDancer))
            {
                _shots.Grant(_tuning.DancerShots);
            }
        }

        private void OnFired()
        {
            _shots.Consume();
            Refresh();
        }

        private void Refresh()
        {
            var state = new StanceState(_isMoving, _still.IsStill, _rig.Scene.Dodge.IsPlanted, _shots.HasCharges);
            _calculator.Apply(state);
        }
    }
}
