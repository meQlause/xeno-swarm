using System;
using ALS.Core;
using ALS.Enemies;
using ALS.UI;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace ALS.Game
{
    public sealed class ChapterCampaignFlow
    {
        private const string FinalCompletionId = "campaign:complete";
        private const string FirstChapterId = "ch1";
        private const string PrologName = "Prolog";
        private const string AfterBossPrefix = "after:";
        private const string SeenPrefix = "seen:";
        private const string EntrancePrefix = "entrance:";
        private readonly string _chapter;
        private readonly BannerView _banner;
        private readonly BossSpawner _bosses;
        private readonly StoryCutscenes _cutscenes;
        private string _bossZone;
        private bool _transitioning;
        private StoryProgress _progress;
        private ChapterSaver _saver;

        public ChapterCampaignFlow(string chapter, BannerView banner, SkillWorld world, GameObject player)
        {
            _chapter = chapter;
            _banner = banner;
            _bosses = world.Bosses;
            _cutscenes = StoryCutscenes.Create(
                chapter,
                world.Scale,
                new CutsceneStage(player, banner.GetComponentInParent<Canvas>().rootCanvas)
            );
            Route = StoryRoute.Create(chapter, banner, player.transform, _cutscenes);
        }

        public StoryRoute Route { get; }

        public static void Restore(ChapterZone[] zones, StoryProgress progress)
        {
            foreach (var zone in zones)
            {
                zone.Restore(progress.IsCompleted(zone.ZoneId));
            }
        }

        public static Vector3 RespawnPoint(Checkpoint[] checkpoints, string checkpointId, Vector3 start)
        {
            var found = Array.Find(checkpoints, checkpoint => checkpoint.CheckpointId == checkpointId);
            return found != null ? found.RespawnPosition : start;
        }

        public void Bind(ChapterSaver saver, ChapterZone[] zones)
        {
            _saver = saver;
            _progress = saver.Progress;
            Route.Bind(_progress);
            foreach (var zone in zones)
            {
                zone.MarkStory(_cutscenes.Has(zone.ZoneId));
            }

            if (saver.IsNewGame && _chapter == FirstChapterId)
            {
                _cutscenes.PlayOpening(PrologName);
            }

            _bosses.Died += (_, _) =>
            {
                if (_bossZone == null)
                {
                    return;
                }

                _progress.Complete(_bossZone);
                _saver.Autosave();
                _cutscenes.TryNarrate(AfterBossPrefix + _bossZone);
                _bossZone = null;
                _banner.Show("Area secured. Keep moving.");
            };
        }

        public void Spotted(StoryEnemyKind kind, Vector3 spot)
        {
            var key = SeenPrefix + kind;
            if (!_cutscenes.IsBusy && !_progress.IsCompleted(key) && _cutscenes.TryNarrate(key, spot))
            {
                _progress.Complete(key);
            }
        }

        public void Enter(ChapterZone zone)
        {
            if (zone.BossHealth > 0 && _bossZone == null && !_progress.IsCompleted(zone.ZoneId))
            {
                _bossZone = zone.ZoneId;
                _bosses.StartStoryBoss(zone.BossSpawnPosition, zone.Title, zone.BossHealth);
                Introduce(zone);
            }

            if (zone.IsExit)
            {
                Leave(zone);
            }
            else if (!_progress.IsCompleted(zone.ZoneId) && _cutscenes.TryNarrate(zone.ZoneId))
            {
                _progress.Complete(zone.ZoneId);
            }
        }

        public void Tick()
        {
            if (!_cutscenes.IsBusy)
            {
                _saver.Tick();
            }
        }

        public void Autosave()
        {
            if (!_cutscenes.IsBusy)
            {
                _saver.Autosave();
            }
        }

        public void Arrive(bool isPlaced) => _cutscenes.Arrive(isPlaced);

        public void ResetEncounter()
        {
            if (_bossZone != null)
            {
                _bosses.Dismiss();
                _bossZone = null;
            }
        }

        private void Introduce(ChapterZone zone)
        {
            var key = EntrancePrefix + zone.ZoneId;
            if (!_progress.IsCompleted(key) && _cutscenes.TryIntroduce(zone.BossSpawnPosition, zone.Title))
            {
                _progress.Complete(key);
            }
        }

        private void Leave(ChapterZone zone)
        {
            if (_transitioning)
            {
                return;
            }

            if (!string.IsNullOrEmpty(zone.ExitRequirement) && !_progress.IsCompleted(zone.ExitRequirement))
            {
                _banner.Show("Defeat the guardian to open the way.");
                return;
            }

            var next = StoryCampaign.NextChapter(_chapter);
            if (next == null)
            {
                _progress.Complete(FinalCompletionId);
                _saver.Finish(zone.ExitCheckpoint);
                _banner.Show("Last Light · Campaign complete");
                return;
            }

            var destination = StoryCampaign.SceneForChapter(next);
            if (Application.CanStreamedLevelBeLoaded(destination))
            {
                _saver.Leave(next);
                _transitioning = true;
                SceneManager.LoadSceneAsync(destination);
            }
        }
    }
}
