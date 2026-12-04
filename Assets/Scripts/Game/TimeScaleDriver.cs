using ALS.Core;
using UnityEngine;

namespace ALS.Game
{
    public static class TimeScaleDriver
    {
        public static void Bind(GameStateMachine states, TimeScaleController scale)
        {
            states.Changed += state => Apply(scale, state);
            scale.Changed += value => Time.timeScale = value;
        }

        private static void Apply(TimeScaleController scale, GameState state)
        {
            Set(scale, TimeScaleSource.Pause, state == GameState.Paused);
            Set(scale, TimeScaleSource.LevelUp, state == GameState.LevelUp);
            Set(scale, TimeScaleSource.Workbench, state == GameState.Workbench);
        }

        private static void Set(TimeScaleController scale, TimeScaleSource source, bool isActive)
        {
            if (isActive)
            {
                scale.Request(source, 0f);
                return;
            }

            scale.Release(source);
        }
    }
}
