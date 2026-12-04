using ALS.Audio;
using ALS.Core;
using UnityEngine;

namespace ALS.Game
{
    public class AmbushWarning
    {
        private readonly SkillRig _rig;
        private readonly SkillTuning _tuning;
        private readonly Cooldown _cooldown = new Cooldown();

        public AmbushWarning(SkillRig rig, SkillTuning tuning)
        {
            _rig = rig;
            _tuning = tuning;
        }

        public void Bind()
        {
            _rig.World.Burrows.RumbleStarted += OnRumble;
        }

        public void Tick(float deltaTime)
        {
            _cooldown.Tick(deltaTime);
        }

        private void OnRumble(Vector3 position)
        {
            if (!_cooldown.IsReady || !_rig.Stats.IsActive(UpgradeEffect.SixthSense))
            {
                return;
            }

            _cooldown.Start(_tuning.WarningCooldownSeconds);
            _rig.Feedback.Banner.Show(_tuning.WarningText);
            _rig.Feedback.Sfx.Play(SoundId.WeaponReady, position);
        }
    }
}
