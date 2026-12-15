using ALS.Core;
using ALS.Progression;

namespace ALS.Game
{
    public class WaveProgress
    {
        public WaveProgress(ExperienceTracker tracker, LevelUpFlow levelUp, StatModifiers stats, ProgressionData data)
        {
            Tracker = tracker;
            LevelUp = levelUp;
            Stats = stats;
            Data = data;
        }

        public ExperienceTracker Tracker { get; }

        public LevelUpFlow LevelUp { get; }

        public StatModifiers Stats { get; }

        public ProgressionData Data { get; }
    }
}
