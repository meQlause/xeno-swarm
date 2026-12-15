using System;

namespace ALS.Progression
{
    public class ExperienceTracker
    {
        private readonly LevelCurve _curve;
        private int _xp;

        public ExperienceTracker(LevelCurve curve)
        {
            _curve = curve;
            Level = 1;
        }

        public event Action<float, int> ExperienceChanged;

        public event Action<int> LeveledUp;

        public int Level { get; private set; }

        public float Progress => (float)_xp / _curve.XpForNextLevel(Level);

        public void Reset()
        {
            _xp = 0;
            Level = 1;
            ExperienceChanged?.Invoke(Progress, Level);
        }

        public void Add(int amount)
        {
            if (amount <= 0)
            {
                return;
            }

            _xp += amount;
            while (_xp >= _curve.XpForNextLevel(Level))
            {
                _xp -= _curve.XpForNextLevel(Level);
                Level++;
                LeveledUp?.Invoke(Level);
            }

            ExperienceChanged?.Invoke(Progress, Level);
        }
    }
}
