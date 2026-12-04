using ALS.Core;

namespace ALS.Game
{
    public readonly struct SkillRig
    {
        public SkillRig(StatModifiers stats, SkillScene scene, SkillWorld world, SkillFeedback feedback)
        {
            Stats = stats;
            Scene = scene;
            World = world;
            Feedback = feedback;
        }

        public StatModifiers Stats { get; }

        public SkillScene Scene { get; }

        public SkillWorld World { get; }

        public SkillFeedback Feedback { get; }
    }
}
