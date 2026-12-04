using ALS.Audio;
using ALS.Combat;

namespace ALS.Game
{
    public class RescueDriver
    {
        private readonly SkillRig _rig;
        private readonly SkillTuning _tuning;

        public RescueDriver(SkillRig rig, SkillTuning tuning)
        {
            _rig = rig;
            _tuning = tuning;
        }

        public void Bind()
        {
            var rule = new LastBreath(_rig.Stats, _tuning.RescueHealthFraction);
            var health = _rig.Scene.Health;
            health.Health.SetDeathSave(rule);
            health.Health.Rescued += OnRescued;
            _rig.World.Chapter.CheckpointReached += rule.Rearm;
            _rig.World.Chapter.Respawned += rule.Rearm;
        }

        private void OnRescued()
        {
            var position = _rig.Scene.Health.transform.position;
            _rig.Scene.Health.GrantInvulnerability(_tuning.RescueGraceSeconds);
            _rig.Feedback.Effects.Revive(position);
            _rig.Feedback.Sfx.Play(SoundId.LastBreath, position);
        }
    }
}
