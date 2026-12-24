using ALS.Player;
using ALS.UI;
using ALS.Weapons;
using UnityEngine;

namespace ALS.Game
{
    public class ReloadDial
    {
        private readonly ReloadDialMotion _motion = new ReloadDialMotion();
        private readonly ReloadDialView _view;
        private readonly PlayerController _player;
        private ReloadClock _clock;

        public ReloadDial(ReloadDialView view, PlayerController player)
        {
            _view = view;
            _player = player;
        }

        public void Tick(ReloadClock clock)
        {
            Follow(clock);
            _motion.Step(Time.deltaTime, Time.unscaledDeltaTime);
            _view.Render(_motion);
        }

        private void Follow(ReloadClock clock)
        {
            if (!_player.isActiveAndEnabled)
            {
                _motion.Hide();
                return;
            }

            if (clock.IsRunning)
            {
                _clock = clock;
                _motion.Run(clock.Progress, clock.SecondsLeft);
                return;
            }

            if (clock == _clock && clock.HasFinished)
            {
                _motion.Finish();
                return;
            }

            _motion.Cancel();
        }
    }
}
