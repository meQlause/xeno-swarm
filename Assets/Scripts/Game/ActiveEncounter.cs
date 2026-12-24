using ALS.Enemies;

namespace ALS.Game
{
    public sealed class ActiveEncounter
    {
        private readonly float _halfway;

        public ActiveEncounter(ChapterZone zone, EncounterData data, bool isHalfDone)
        {
            Zone = zone;
            Run = data.CreateRun();
            _halfway = data.HalfwaySeconds;
            IsHalfDone = isHalfDone;
            if (isHalfDone)
            {
                Run.SkipTo(_halfway);
            }
        }

        public ChapterZone Zone { get; }

        public int Alive { get; set; }

        public EncounterRun Run { get; }

        public bool IsHalfDone { get; private set; }

        public bool TryPassHalf()
        {
            if (IsHalfDone || !Run.HasPassed(_halfway))
            {
                return false;
            }

            IsHalfDone = true;
            return true;
        }
    }
}
