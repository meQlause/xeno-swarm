using ALS.Audio;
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
        private bool _wasStill;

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
            _rig.Scene.Dodge.PlantChanged += OnPlantChanged;
            _rig.Scene.Weapon.Fired += OnFired;
        }

        public void Tick(float deltaTime)
        {
            var speed = _tuning.MovingSpeed;
            _isMoving = _rig.Scene.Player.Velocity.sqrMagnitude > speed * speed;
            _still.Tick(deltaTime, _isMoving);
            if (_still.IsStill && !_wasStill && _rig.Stats.IsActive(UpgradeEffect.Brace))
            {
                _rig.Feedback.Sfx.Play(SoundId.BraceReady);
            }

            _wasStill = _still.IsStill;
            Refresh();
        }

        private void OnPlantChanged(bool isPlanted)
        {
            Refresh();
            var point = _rig.Scene.Player.transform.position;
            if (isPlanted)
            {
                _rig.Feedback.Effects.Plant(point);
            }
            else
            {
                _rig.Feedback.Effects.Release(point);
            }

            _rig.Feedback.Sfx.Play(isPlanted ? SoundId.SiegePlant : SoundId.SiegeUnplant);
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
            if (_shots.HasCharges && _rig.Stats.IsActive(UpgradeEffect.BulletDancer))
            {
                _rig.Feedback.Sfx.Play(SoundId.DancerShot);
            }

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
