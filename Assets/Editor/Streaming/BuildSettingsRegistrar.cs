using System.Collections.Generic;
using UnityEditor;

namespace ALS.Editor.Streaming
{
    public static class BuildSettingsRegistrar
    {
        public static int Add(IEnumerable<string> scenePaths)
        {
            var scenes = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
            var added = 0;
            foreach (var path in scenePaths)
            {
                if (!scenes.Exists(scene => scene.path == path))
                {
                    scenes.Add(new EditorBuildSettingsScene(path, true));
                    added++;
                }
            }

            EditorBuildSettings.scenes = scenes.ToArray();
            return added;
        }
    }
}
