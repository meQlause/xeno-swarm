using System.Collections.Generic;
using ALS.Core;

namespace ALS.Enemies
{
    internal sealed class WaveQueue
    {
        private readonly List<StoryEnemyKind> _kinds = new List<StoryEnemyKind>();
        private int _cursor;

        internal void Plan(int wave, IRandomSource random, bool isComposed)
        {
            _kinds.Clear();
            _cursor = 0;
            if (isComposed)
            {
                WaveComposition.PlanWave(wave, random, _kinds);
            }
        }

        internal StoryEnemyKind Next()
        {
            return _cursor < _kinds.Count ? _kinds[_cursor++] : StoryEnemyKind.Crawler;
        }
    }
}
