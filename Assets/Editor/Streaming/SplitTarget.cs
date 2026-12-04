using UnityEngine.SceneManagement;

namespace ALS.Editor.Streaming
{
    public readonly struct SplitTarget
    {
        public SplitTarget(Scene scene, string scenesFolder, string layoutPath, bool isDryRun)
        {
            Scene = scene;
            ScenesFolder = scenesFolder;
            LayoutPath = layoutPath;
            IsDryRun = isDryRun;
        }

        public Scene Scene { get; }

        public string ScenesFolder { get; }

        public string LayoutPath { get; }

        public bool IsDryRun { get; }

        public string ScenePathOf(string sceneName)
        {
            return $"{ScenesFolder}/{sceneName}.unity";
        }
    }
}
