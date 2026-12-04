using ALS.Audio;
using ALS.Core;
using UnityEngine;

namespace ALS.Game
{
    public class RollSkills
    {
        private readonly SkillRig _rig;
        private readonly SkillTuning _tuning;
        private readonly ActiveSkillData _active;
        private readonly SkillBlast _blast;
        private readonly Cooldown _slow = new Cooldown();
        private bool _isSlowed;

        public RollSkills(SkillRig rig, SkillTuning tuning, ActiveSkillData active, SkillBlast blast)
        {
            _rig = rig;
            _tuning = tuning;
            _active = active;
            _blast = blast;
        }

        public void Bind()
        {
            _rig.Scene.Health.Evaded += OnEvaded;
            _rig.Scene.Dodge.Launched += OnLaunched;
        }

        public void Tick(float realDeltaTime)
        {
            _slow.Tick(realDeltaTime);
            if (_isSlowed && _slow.IsReady)
            {
                _isSlowed = false;
                _rig.World.Scale.Release(TimeScaleSource.PerfectDodge);
            }
        }

        private void OnEvaded()
        {
            var dodge = _rig.Scene.Dodge;
            var isPerfect = dodge.IsAirborne && dodge.RollSeconds <= _tuning.PerfectWindowSeconds;
            if (!isPerfect || _isSlowed || !_rig.Stats.IsActive(UpgradeEffect.PerfectDodge))
            {
                return;
            }

            _isSlowed = true;
            _slow.Start(_tuning.PerfectSlowSeconds);
            _rig.World.Scale.Request(TimeScaleSource.PerfectDodge, _tuning.PerfectSlowScale);
            _rig.Feedback.Sfx.Play(SoundId.PerfectDodge);
        }

        private void OnLaunched()
        {
            if (_rig.Stats.IsActive(UpgradeEffect.FlickerRoll) && _rig.Scene.Dodge.IsChained)
            {
                _rig.Feedback.Sfx.Play(SoundId.FlickerRoll);
            }

            if (_rig.Stats.IsActive(UpgradeEffect.Blitz))
            {
                Blitz(_rig.Scene.Player.transform.position);
            }
        }

        private void Blitz(Vector3 origin)
        {
            var damage = Mathf.RoundToInt(_active.BlitzDamage * (1f + _rig.Stats.DamageBonus));
            _blast.Hurt(origin, _active.BlitzRadius, damage);
            _blast.Push(origin, _active.BlitzRadius, new PushSpec(_active.BlitzPush, 1f, 0f));
            _rig.Feedback.Effects.Blitz(origin);
            _rig.Feedback.Sfx.Play(SoundId.BlitzPunch);
        }
    }
}
