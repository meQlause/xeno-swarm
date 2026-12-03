using System;

namespace ALS.Progression
{
    public class LevelCurve
    {
        private readonly LevelCurveSettings _settings;

        public LevelCurve(LevelCurveSettings settings)
        {
            _settings = settings;
        }

        public int XpForNextLevel(int level)
        {
            var xp = _settings.BaseXp * Math.Pow(level, _settings.Exponent);
            return (int)Math.Round(xp, MidpointRounding.AwayFromZero);
        }
    }
}
