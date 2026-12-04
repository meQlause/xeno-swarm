using System;
using System.Collections.Generic;
using System.IO;
using ALS.Streaming;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace ALS.Editor.Streaming
{
    public static class ChapterSplitter
    {
        public static List<string> Run(SplitTarget target)
        {
            var log = new List<string>();
            var map = AreaRoots.FindMap(target.Scene);
            if (map == null)
            {
                log.Add($"No root named *{AreaRoots.MapSuffix} in scene {target.Scene.name}.");
                return log;
            }

            var roots = AreaRoots.Find(map);
            if (roots.Count == 0)
            {
                log.Add($"{map.name} has no A# area roots left: nothing to split.");
                return log;
            }

            AreaReferenceScan.Run(target.Scene, roots, log);
            var prefix = map.name.Substring(0, map.name.Length - AreaRoots.MapSuffix.Length);
            var fresh = new List<StreamingArea>();
            foreach (var root in roots)
            {
                fresh.Add(SplitArea(root, prefix, target, log));
            }

            Finish(target, fresh, log);
            return log;
        }

        private static StreamingArea SplitArea(Transform root, string prefix, SplitTarget target, List<string> log)
        {
            var sceneName = $"{target.Scene.name}_{root.name}";
            var bounds = AreaRoots.Bounds(root);
            var area = new StreamingArea(root.name, sceneName, bounds);
            area.Assign(FindVegetation($"{prefix}_Veg_{root.name}"), Array.Empty<string>());
            var path = target.ScenePathOf(sceneName);
            log.Add($"{(target.IsDryRun ? "Would move" : "Moved")} {root.name} -> {path}, bounds {bounds}");
            if (!target.IsDryRun)
            {
                AreaSceneWriter.Move(root, path);
            }

            return area;
        }

        private static void Finish(SplitTarget target, List<StreamingArea> fresh, List<string> log)
        {
            if (target.IsDryRun)
            {
                log.Add($"Dry run: {target.LayoutPath} would list {fresh.Count} areas. Nothing changed.");
                return;
            }

            var layout = LayoutBuilder.Write(target, fresh);
            var paths = new List<string>();
            for (var index = 0; index < layout.Count; index++)
            {
                paths.Add(target.ScenePathOf(layout.Area(index).SceneName));
            }

            var added = BuildSettingsRegistrar.Add(paths);
            log.Add($"Layout {target.LayoutPath}: {layout.Count} areas, {added} scenes added to Build Settings.");
            StreamingSceneSetup.Apply(target.Scene, layout, log);
            EditorSceneManager.SaveScene(target.Scene);
        }

        private static TextAsset FindVegetation(string assetName)
        {
            foreach (var guid in AssetDatabase.FindAssets($"{assetName} t:TextAsset"))
            {
                var path = AssetDatabase.GUIDToAssetPath(guid);
                if (Path.GetFileNameWithoutExtension(path) == assetName)
                {
                    return AssetDatabase.LoadAssetAtPath<TextAsset>(path);
                }
            }

            return null;
        }
    }
}
