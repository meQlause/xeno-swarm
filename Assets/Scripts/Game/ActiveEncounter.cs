using ALS.Enemies;

namespace ALS.Game
{
    public sealed class ActiveEncounter
    {
        public ActiveEncounter(ChapterZone zone, EncounterRun run)
        {
            Zone = zone;
            Run = run;
        }

        public ChapterZone Zone { get; }

        public int Alive { get; set; }

        public EncounterRun Run { get; }
    }
}
