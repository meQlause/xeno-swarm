using System;
using System.Collections;
using System.IO;
using System.Linq;
using ALS.Enemies;
using ALS.Game;
using ALS.Navigation;
using ALS.Player;
using ALS.Streaming;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace ALS.Tests.PlayMode
{
    public class BossFloorTests
    {
        private const string SaveFolderKey = "ALS_STORY_SAVE_DIRECTORY";
        private const float LoadSeconds = 20f;
        private const float ArrivalSeconds = 3f;
        private const float BuriedSeconds = 2f;
        private const float FloorReach = 2f;
        private const float FlingReach = 10f;
        private static readonly string[] _chapters = { "ch2", "ch3", "ch4", "ch5", "ch7", "ch8" };
        private string _previousFolder;
        private string _folder;

        [SetUp]
        public void SetUp()
        {
            _previousFolder = Environment.GetEnvironmentVariable(SaveFolderKey);
            _folder = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
            Environment.SetEnvironmentVariable(SaveFolderKey, _folder);
        }

        [TearDown]
        public void TearDown()
        {
            Environment.SetEnvironmentVariable(SaveFolderKey, _previousFolder);
            if (Directory.Exists(_folder))
            {
                Directory.Delete(_folder, true);
            }
        }

        [UnityTest]
        public IEnumerator KaiAndTheBossKeepTheirFloorWhenTheBossRisesOnTopOfKai(
            [ValueSource(nameof(_chapters))] string chapter,
            [Values(true, false)] bool isGridInTheArena
        )
        {
            yield return SceneManager.LoadSceneAsync(StoryCampaign.SceneForChapter(chapter));
            var streamer = UnityEngine.Object.FindAnyObjectByType<ZoneStreamer>();
            var deadline = Time.realtimeSinceStartup + LoadSeconds;
            yield return new WaitUntil(() => streamer.IsSettled || Time.realtimeSinceStartup >= deadline);
            yield return new WaitForSecondsRealtime(ArrivalSeconds);

            var director = UnityEngine.Object.FindAnyObjectByType<ChapterDirector>();
            var player = UnityEngine.Object.FindAnyObjectByType<PlayerController>();
            var bosses = UnityEngine.Object.FindAnyObjectByType<BossSpawner>();
            var arena = director.Zones.Single(zone => zone.BossHealth > 0);
            var spot = arena.BossSpawnPosition;
            if (isGridInTheArena)
            {
                UnityEngine.Object.FindAnyObjectByType<FlowFieldService>().Recentre(arena.transform.position);
            }

            player.Teleport(spot);
            bosses.StartStoryBoss(spot, arena.Title, arena.BossHealth);
            yield return new WaitForSecondsRealtime(BuriedSeconds);

            var slid = Vector3.ProjectOnPlane(player.transform.position - spot, Vector3.up);
            Assert.That(slid.magnitude, Is.LessThan(FlingReach), "Kai was flung away from the boss");
            AssertOnFloor(player.transform.position, "Kai");
            Assert.That(bosses.TryGetActivePosition(out var stand), Is.True);
            AssertOnFloor(stand, arena.Title);
        }

        private static void AssertOnFloor(Vector3 position, string who)
        {
            var layer = LayerMask.GetMask("Ground");
            var hasFloor = Physics.Raycast(position + Vector3.up, Vector3.down, FloorReach, layer);
            Assert.That(hasFloor, Is.True, $"{who} has no floor at {position}");
        }
    }
}
