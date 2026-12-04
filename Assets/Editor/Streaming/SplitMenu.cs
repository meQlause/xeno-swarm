using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace ALS.Editor.Streaming
{
    public static class SplitMenu
    {
        private const string LayoutFolder = "Assets/Data/Story";
        private const string ScenesFolder = "Assets/Scenes/Story";

        [MenuItem("ALS/Streaming/Split Chapter Into Areas")]
        private static void Split()
        {
            Run(false);
        }

        [MenuItem("ALS/Streaming/Split Chapter Into Areas (Dry Run)")]
        private static void DryRun()
        {
            Run(true);
        }

        private static void Run(bool isDryRun)
        {
            var scene = SceneManager.GetActiveScene();
            if (string.IsNullOrEmpty(scene.path))
            {
                Debug.LogError("Save the chapter scene first.");
                return;
            }

            var prefix = scene.name.Split('_')[0];
            var target = new SplitTarget(
                scene,
                $"{ScenesFolder}/{scene.name}",
                $"{LayoutFolder}/{prefix}_Layout.asset",
                isDryRun
            );
            Debug.Log(string.Join("\n", ChapterSplitter.Run(target)));
        }
    }
}
