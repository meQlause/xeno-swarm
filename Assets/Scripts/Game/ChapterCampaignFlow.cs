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
        private readonly string _chapter;
        private readonly BannerView _banner;
        private readonly BossSpawner _bosses;
        private string _bossZone;
        private bool _transitioning;

        public ChapterCampaignFlow(string chapter, BannerView banner, BossSpawner bosses)
        {
            _chapter = chapter;
            _banner = banner;
            _bosses = bosses;
        }

        public static void Restore(ChapterZone[] zones, StoryProgress progress)
        {
            foreach (var zone in zones)
            {
                zone.Restore(progress.IsCompleted(zone.ZoneId));
            }
        }

        public void Bind(StoryProgress progress)
        {
            _bosses.Died += (_, _) =>
            {
                if (_bossZone == null)
                {
                    return;
                }

                progress.Complete(_bossZone);
                _bossZone = null;
                _banner.Show("Area secured. Keep moving.");
            };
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
            else if (!string.IsNullOrEmpty(zone.StoryMessage) && !progress.IsCompleted(zone.ZoneId))
            {
                _banner.Show(zone.StoryMessage);
                progress.Complete(zone.ZoneId);
            }
        }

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
