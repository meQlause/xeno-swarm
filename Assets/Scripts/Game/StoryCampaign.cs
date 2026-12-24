using System;
using ALS.Core;
using UnityEngine;

namespace ALS.Game
{
    public static class StoryCampaign
    {
        public const string SaveName = "story_save.json";

        private const string NewStoryLabel = "Start the story";
        private const string ContinuePrefix = "Continue ";

        private static readonly string[] _scenes =
        {
            GameModeRules.StoryScene,
            "Ch2_WhisperingCanyon",
            "Ch3_SporeMarsh",
            "Ch4_GlassDesert",
            "Ch5_HiveTunnels",
            "Ch6_IceOutpost",
            "Ch7_SunkenLab",
            "Ch8_LastLight",
        };

        public static string SceneForChapter(string chapterId)
        {
            var index = Array.FindIndex(_scenes, scene => ChapterOf(scene) == chapterId);
            return index >= 0 ? _scenes[index] : _scenes[0];
        }

        public static string NextChapter(string chapterId)
        {
            var index = Array.FindIndex(_scenes, scene => ChapterOf(scene) == chapterId);
            return index >= 0 && index + 1 < _scenes.Length ? ChapterOf(_scenes[index + 1]) : null;
        }

        public static StorySave Advance(StoryProgress progress, string next)
        {
            return new StorySave(next, null, Array.Empty<string>(), progress.Inventory);
        }

        public static void Continue()
        {
            var saved = new StorySaveFile(SaveName).Load();
            var destination = SceneForChapter(saved?.ChapterId);
            SceneTravel.Load(Application.CanStreamedLevelBeLoaded(destination) ? destination : _scenes[0]);
        }

        public static string ContinueLabel()
        {
            var chapter = new StorySaveFile(SaveName).Load()?.ChapterId;
            return string.IsNullOrEmpty(chapter)
                ? NewStoryLabel
                : ContinuePrefix + SceneTitles.For(SceneForChapter(chapter));
        }

        private static string ChapterOf(string scene)
        {
            return scene.Substring(0, 3).ToLowerInvariant();
        }
    }
}
