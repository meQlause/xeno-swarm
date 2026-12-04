using ALS.Combat;
using ALS.Progression;

namespace ALS.Game
{
    public static class HealthWiring
    {
        public static void Bind(ChapterDirector chapter, Health health, MedkitStock stock, StoryEconomyData economy)
        {
            chapter.CheckpointReached += () =>
                health.Heal(HealRules.Amount(health.Max, economy.CheckpointHealFraction));
            chapter.Respawned += () => stock.Restore(chapter.Progress.MedkitsAtSave);
        }
    }
}
