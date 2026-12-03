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
            if (state == GameState.Paused)
            {
                scale.Request(TimeScaleSource.Pause, 0f);
                return;
            }

            scale.Release(TimeScaleSource.Pause);
        }
    }
}
