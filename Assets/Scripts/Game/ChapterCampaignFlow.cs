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
        private readonly string _chapter;
        private readonly BannerView _banner;
        private readonly BossSpawner _bosses;
        private readonly StoryCutscenes _cutscenes;
        private string _bossZone;
        private bool _transitioning;
        private StoryProgress _progress;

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

        public void Bind(StoryProgress progress, ChapterZone[] zones, bool isNewGame)
        {
            _progress = progress;
            Route.Bind(progress);
            foreach (var zone in zones)
            {
                zone.MarkStory(_cutscenes.Has(zone.ZoneId));
            }

            if (isNewGame && _chapter == FirstChapterId)
            {
                _cutscenes.PlayOpening(PrologName);
            }

            _bosses.Died += (_, _) =>
            {
                if (_bossZone == null)
                {
                    return;
                }

                progress.Complete(_bossZone);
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

        public void Enter(ChapterZone zone, StoryProgress progress, StorySaveFile file)
        {
            if (zone.BossHealth > 0 && _bossZone == null && !progress.IsCompleted(zone.ZoneId))
            {
                _bossZone = zone.ZoneId;
                _bosses.StartStoryBoss(zone.BossSpawnPosition, zone.Title, zone.BossHealth);
            }

            if (zone.IsExit)
            {
                Leave(zone, progress, file);
            }
            else if (!progress.IsCompleted(zone.ZoneId) && _cutscenes.TryNarrate(zone.ZoneId))
            {
                progress.Complete(zone.ZoneId);
            }
        }

        public void Arrive(bool isPlaced) => _cutscenes.Arrive(isPlaced);

        public void ResetEncounter()
        {
            if (_bossZone != null)
            {
                _bosses.ResetStoryBoss();
                _bossZone = null;
            }
        }

        private void Leave(ChapterZone zone, StoryProgress progress, StorySaveFile file)
        {
            if (_transitioning)
            {
                return;
            }

            if (!string.IsNullOrEmpty(zone.ExitRequirement) && !progress.IsCompleted(zone.ExitRequirement))
            {
                _banner.Show("Defeat the guardian to open the way.");
                return;
            }

            var next = StoryCampaign.NextChapter(_chapter);
            if (next == null)
            {
                progress.Complete(FinalCompletionId);
                file.Write(progress.ToSave(_chapter, zone.ExitCheckpoint));
                _banner.Show("Last Light · Campaign complete");
                return;
            }

            var destination = StoryCampaign.SceneForChapter(next);
            if (Application.CanStreamedLevelBeLoaded(destination))
            {
                file.Write(StoryCampaign.Advance(progress, next));
                _transitioning = true;
                SceneManager.LoadSceneAsync(destination);
            }
        }
    }
}
