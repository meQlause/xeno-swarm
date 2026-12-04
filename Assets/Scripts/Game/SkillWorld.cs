using ALS.Core;
using ALS.Enemies;

namespace ALS.Game
{
    public readonly struct SkillWorld
    {
        public SkillWorld(BurrowSpawner burrows, BossSpawner bosses, ChapterDirector chapter, TimeScaleController scale)
        {
            Burrows = burrows;
            Bosses = bosses;
            Chapter = chapter;
            Scale = scale;
        }

        public BurrowSpawner Burrows { get; }

        public BossSpawner Bosses { get; }

        public ChapterDirector Chapter { get; }

        public TimeScaleController Scale { get; }
    }
}
