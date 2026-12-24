using System;
using System.Collections;
using System.IO;
using System.Linq;
using ALS.Enemies;
using ALS.Game;
using ALS.Player;
using ALS.Streaming;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace ALS.Tests.PlayMode
{
    public class CampaignSceneTests
    {
        private const float ArrivalSeconds = 3f;
        private const float FadeSeconds = 0.3f;
        private const string SaveFolderKey = "ALS_STORY_SAVE_DIRECTORY";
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
        public IEnumerator AllChapterEntrancesLoadPlayerAndStreamTheirStartingArea()
        {
            for (var index = 2; index <= 8; index++)
            {
                var chapter = $"ch{index}";
                var name = StoryCampaign.SceneForChapter(chapter);
                Assert.That(Application.CanStreamedLevelBeLoaded(name), Is.True, name);
                yield return SceneManager.LoadSceneAsync(name);
                var player = UnityEngine.Object.FindAnyObjectByType<PlayerRespawn>();
                var streamer = UnityEngine.Object.FindAnyObjectByType<ZoneStreamer>();
                Assert.That(player, Is.Not.Null, name);
                Assert.That(streamer, Is.Not.Null, name);
                Assert.That(streamer.Layout.Count, Is.GreaterThanOrEqualTo(7), name);
                yield return WaitUntilReady(streamer);
                Assert.That(SceneManager.sceneCount, Is.GreaterThan(1), name);
                Assert.That(
                    Physics.Raycast(player.transform.position + Vector3.up, Vector3.down, 5f, 1 << 10),
                    Is.True,
                    name
                );
            }
        }

        [UnityTest]
        public IEnumerator CanyonBridgeOpensAfterTheCellsAndPowerUpFight()
        {
            yield return SceneManager.LoadSceneAsync(StoryCampaign.SceneForChapter("ch2"));
            var director = UnityEngine.Object.FindAnyObjectByType<ChapterDirector>();
            var streamer = UnityEngine.Object.FindAnyObjectByType<ZoneStreamer>();
            yield return WaitUntilReady(streamer);
            var pylon = GameObject.Find("PY1").GetComponent<ChapterDevice>();
            var bridge = GameObject.Find("BR1").GetComponent<ChapterDevice>();
            pylon.Tick(pylon.transform.position);
            Assert.That(director.Progress.IsCompleted("PY1"), Is.False);

            TouchDevice("PC1");
            TouchDevice("PC2");
            pylon.Tick(pylon.transform.position);
            Assert.That(director.Progress.IsCompleted("PY1"), Is.True);
            bridge.Tick(bridge.transform.position);
            Assert.That(director.Progress.IsCompleted("BR1"), Is.False);

            director.Progress.Complete("E10");
            bridge.Tick(bridge.transform.position);
            Assert.That(director.Progress.IsCompleted("BR1"), Is.True);
        }

        [UnityTest]
        public IEnumerator StoryExitOpensTheNextChapterWithTheSameInventory()
        {
            yield return SceneManager.LoadSceneAsync(GameModeRules.StoryScene);
            yield return WaitUntilReady(UnityEngine.Object.FindAnyObjectByType<ZoneStreamer>());
            var director = UnityEngine.Object.FindAnyObjectByType<ChapterDirector>();
            director.Progress.Inventory.Scrap = 123;
            director.Progress.Complete("panel:ch1");
            var exit = UnityEngine.Object.FindObjectsByType<ChapterZone>().Single(zone => zone.IsExit);
            exit.Tick(exit.transform.position);

            var destination = StoryCampaign.SceneForChapter("ch2");
            var deadline = Time.realtimeSinceStartup + 20f;
            yield return new WaitUntil(() =>
                SceneManager.GetActiveScene().name == destination || Time.realtimeSinceStartup >= deadline
            );
            Assert.That(SceneManager.GetActiveScene().name, Is.EqualTo(destination));
            var save = new StorySaveFile(StoryCampaign.SaveName).Load("ch2");
            Assert.That(save.Inventory.Scrap, Is.EqualTo(123));
            Assert.That(save.Completed, Does.Not.Contain("panel:ch1"));
        }

        [UnityTest]
        public IEnumerator AFightWaitsUntilKaiStandsAtTheCheckpointAgain()
        {
            yield return SceneManager.LoadSceneAsync(StoryCampaign.SceneForChapter("ch2"));
            yield return WaitUntilReady(UnityEngine.Object.FindAnyObjectByType<ZoneStreamer>());
            var director = UnityEngine.Object.FindAnyObjectByType<ChapterDirector>();
            var player = UnityEngine.Object.FindAnyObjectByType<PlayerController>();
            var burrows = UnityEngine.Object.FindAnyObjectByType<BurrowSpawner>();
            yield return new WaitForSecondsRealtime(ArrivalSeconds);
            player.Teleport(director.Zones.Single(zone => zone.ZoneId == "E1").transform.position);
            director.RespawnPlayer();
            yield return new WaitForSecondsRealtime(FadeSeconds);
            Assert.That(burrows.Live.Count, Is.Zero);
        }

        [UnityTest]
        public IEnumerator DyingInTheChaseStartsItOver()
        {
            yield return SceneManager.LoadSceneAsync(StoryCampaign.SceneForChapter("ch4"));
            yield return WaitUntilReady(UnityEngine.Object.FindAnyObjectByType<ZoneStreamer>());
            var director = UnityEngine.Object.FindAnyObjectByType<ChapterDirector>();
            director.Progress.Complete("ChaseStart");
            director.RespawnPlayer();
            Assert.That(director.Progress.IsCompleted("ChaseStart"), Is.False);
        }

        private static void TouchDevice(string name)
        {
            var device = GameObject.Find(name).GetComponent<ChapterDevice>();
            device.Tick(device.transform.position);
        }

        private static IEnumerator WaitUntilReady(ZoneStreamer streamer)
        {
            var deadline = Time.realtimeSinceStartup + 20f;
            yield return new WaitUntil(() => streamer.IsSettled || Time.realtimeSinceStartup >= deadline);
            Assert.That(streamer.IsSettled, Is.True, $"Streaming timeout in {SceneManager.GetActiveScene().name}");
        }
    }
}
