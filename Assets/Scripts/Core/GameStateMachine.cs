using System;

namespace ALS.Core
{
    public class GameStateMachine
    {
        public event Action<GameState> Changed;

        public GameState State { get; private set; } = GameState.Playing;

        public bool TryEnter(GameState next)
        {
            if (!IsAllowed(State, next))
            {
                return false;
            }

            State = next;
            Changed?.Invoke(next);
            return true;
        }

        public bool Restart()
        {
            if (State != GameState.GameOver)
            {
                return false;
            }

            State = GameState.Playing;
            Changed?.Invoke(State);
            return true;
        }

        private static bool IsAllowed(GameState source, GameState target)
        {
            if (source == GameState.GameOver || source == target)
            {
                return false;
            }

            return source == GameState.Playing || target == GameState.Playing || target == GameState.GameOver;
        }
    }
}
