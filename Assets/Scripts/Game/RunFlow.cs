using ALS.Combat;
using ALS.Core;
using ALS.Enemies;
using ALS.UI;
using UnityEngine;

namespace ALS.Game
{
    public class RunFlow
    {
        private readonly GameStateMachine _states;
        private readonly SessionStats _stats;
        private readonly HudRoot _hud;
        private readonly GameData _data;
        private float _deathCountdown;
        private bool _isDying;

        public RunFlow(GameStateMachine states, SessionStats stats, HudRoot hud, GameData data)
        {
            _states = states;
            _stats = stats;
            _hud = hud;
            _data = data;
            hud.PauseButton.Pressed += OnPausePressed;
            hud.PauseMenu.Resumed += OnResumed;
            hud.PauseMenu.RestartRequested += OnRestartRequested;
            hud.PauseMenu.QuitRequested += Application.Quit;
            hud.GameOver.RetryRequested += SceneRestart.Reload;
        }

        public void Bind(Health playerHealth, WaveDirector director, BurrowSpawner spawner, BossSpawner bosses)
        {
            playerHealth.Died += OnPlayerDied;
            director.WaveStarted += (wave, _) => _stats.StartWave(wave);
            spawner.CrawlerDied += _ => _stats.AddKill();
            bosses.Died += (_, _) => _stats.AddKill();
        }

        public void Tick(float deltaTime)
        {
            if (_states.State != GameState.Playing)
            {
                return;
            }

            if (!_isDying)
            {
                _stats.Tick(deltaTime);
                return;
            }

            _deathCountdown -= deltaTime;
            if (_deathCountdown <= 0f)
            {
                EndRun();
            }
        }

        private void OnPausePressed()
        {
            _states.TryEnter(GameState.Paused);
        }

        private void OnResumed()
        {
            _states.TryEnter(GameState.Playing);
        }

        private void OnRestartRequested()
        {
            _states.TryEnter(GameState.Playing);
            SceneRestart.Reload();
        }

        private void OnPlayerDied()
        {
            _isDying = true;
            _deathCountdown = _data.DeathDelaySeconds;
            _hud.PauseButton.gameObject.SetActive(false);
        }

        private void EndRun()
        {
            _isDying = false;
            _states.TryEnter(GameState.GameOver);
            var best = _stats.BestWave(PlayerPrefs.GetInt(_data.BestWaveKey, 0));
            PlayerPrefs.SetInt(_data.BestWaveKey, best);
            PlayerPrefs.Save();
            _hud.GameOver.Show(_stats.Wave, _stats.Kills, _stats.Seconds);
        }
    }
}
