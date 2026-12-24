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
        private ChapterDirector _story;
        private TimeScaleController _scale;
        private float _deathCountdown;
        private bool _isDying;
        private bool _isCoop;

        public RunFlow(GameStateMachine states, SessionStats stats, HudRoot hud, GameData data)
        {
            _states = states;
            _stats = stats;
            _hud = hud;
            _data = data;
            hud.PauseButton.Pressed += OnPausePressed;
            hud.PauseMenu.Resumed += OnResumed;
            hud.PauseMenu.RestartRequested += OnRestartRequested;
            hud.PauseMenu.QuitRequested += OnQuitRequested;
            hud.GameOver.RetryRequested += SceneRestart.Reload;
            hud.GameOver.MenuRequested += SceneRestart.LoadMenu;
            hud.PauseMenu.Describe(PauseTexts.WaveRestart, PauseTexts.WaveQuit);
        }

        public SessionStats Stats => _stats;

        public void Bind(Health playerHealth, WaveDirector director, BurrowSpawner spawner, BossSpawner bosses)
        {
            playerHealth.Died += OnPlayerDied;
            director.WaveStarted += (wave, _) => _stats.StartWave(wave);
            spawner.CrawlerDied += _ => _stats.AddKill();
            bosses.Died += (_, _) => _stats.AddKill();
        }

        public void BindStory(ChapterDirector story, TimeScaleController scale)
        {
            _story = story;
            _scale = scale;
            _hud.PauseMenu.Describe(PauseTexts.StoryRestart, PauseTexts.StoryQuit);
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
                FinishDeath();
            }
        }

        public void EndNetRun(int wave, int kills, float seconds)
        {
            _stats.Load(wave, kills, seconds);
            EndRun();
        }

        public void EnterCoop()
        {
            _isCoop = true;
            _hud.PauseButton.EnterCoop();
            _hud.PauseMenu.Describe(PauseTexts.WaveRestart, PauseTexts.CoopQuit);
            _hud.PauseMenu.HideRestart();
        }

        public void Restart()
        {
            if (_states.Restart())
            {
                _stats.Reset();
                _hud.GameOver.Hide();
            }
        }

        public void EndRun()
        {
            _isDying = false;
            _states.TryEnter(GameState.GameOver);
            var saved = PlayerPrefs.GetInt(_data.BestWaveKey, 0);
            var best = _stats.BestWave(saved);
            PlayerPrefs.SetInt(_data.BestWaveKey, best);
            PlayerPrefs.Save();
            _hud.GameOver.Show(_stats.Wave, _stats.Kills, _stats.Seconds);
            _hud.GameOver.ShowBest(best, best > saved);
            if (_isCoop)
            {
                _hud.GameOver.CountDown(_data.SessionResetDelaySeconds);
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
            AutosaveStory();
            SceneRestart.Reload();
        }

        private void OnQuitRequested()
        {
            _states.TryEnter(GameState.Playing);
            AutosaveStory();
            SceneRestart.LoadMenu();
        }

        private void AutosaveStory()
        {
            if (_story != null)
            {
                _story.Autosave();
            }
        }

        private void OnPlayerDied()
        {
            _isDying = true;
            _hud.PauseButton.gameObject.SetActive(false);
            if (_story == null)
            {
                _deathCountdown = _data.DeathDelaySeconds;
                return;
            }

            _deathCountdown = _data.StoryDeathSeconds;
            _scale.Request(TimeScaleSource.Death, _data.StoryDeathTimeScale);
        }

        private void RespawnInStory()
        {
            _isDying = false;
            _scale.Release(TimeScaleSource.Death);
            _story.RespawnPlayer();
            _hud.PauseButton.gameObject.SetActive(true);
        }

        private void FinishDeath()
        {
            if (_story == null)
            {
                EndRun();
                return;
            }

            RespawnInStory();
        }
    }
}
