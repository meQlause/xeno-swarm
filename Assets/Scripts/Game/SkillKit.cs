using ALS.UI;

namespace ALS.Game
{
    public class SkillKit
    {
        private readonly SkillFx _fx;
        private readonly StanceDriver _stance;
        private readonly RollSkills _rolls;
        private readonly RescueDriver _rescue;
        private readonly AmbushWarning _warning;
        private readonly ActiveDriver _active;

        public SkillKit(SkillRig rig, SkillTuning tuning, ActiveSkillData data, StoryHudView hud)
        {
            var blast = new SkillBlast(data.EnemyMask, data.ScanCapacity);
            _fx = rig.Feedback.Effects;
            _stance = new StanceDriver(rig, tuning);
            _rolls = new RollSkills(rig, tuning, data, blast);
            _rescue = new RescueDriver(rig, tuning);
            _warning = new AmbushWarning(rig, tuning);
            _active = new ActiveDriver(rig, data, blast, hud);
        }

        public void Bind()
        {
            _stance.Bind();
            _rolls.Bind();
            _rescue.Bind();
            _warning.Bind();
            _active.Bind();
        }

        public void Tick(float deltaTime, float realDeltaTime)
        {
            _stance.Tick(deltaTime);
            _rolls.Tick(realDeltaTime);
            _warning.Tick(deltaTime);
            _active.Tick(deltaTime);
            _fx.Tick(deltaTime);
        }
    }
}
