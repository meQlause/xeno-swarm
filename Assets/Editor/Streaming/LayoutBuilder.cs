using System;
using System.Collections.Generic;
using System.IO;
using ALS.Game;
using ALS.Streaming;
using UnityEditor;
using UnityEngine;

namespace ALS.Editor.Streaming
{
    public static class LayoutBuilder
    {
        public static ChapterLayout Write(SplitTarget target, List<StreamingArea> fresh)
        {
            var layout = AssetDatabase.LoadAssetAtPath<ChapterLayout>(target.LayoutPath);
            if (layout == null)
            {
                Directory.CreateDirectory(Path.GetDirectoryName(target.LayoutPath));
                layout = ScriptableObject.CreateInstance<ChapterLayout>();
                AssetDatabase.CreateAsset(layout, target.LayoutPath);
            }

            layout.SetAreas(Merge(layout, fresh));
            AssignCheckpoints(layout, target);
            EditorUtility.SetDirty(layout);
            AssetDatabase.SaveAssets();
            return layout;
        }

        private static List<StreamingArea> Merge(ChapterLayout existing, List<StreamingArea> fresh)
        {
            var merged = new List<StreamingArea>(fresh);
            for (var index = 0; index < existing.Count; index++)
            {
                var old = existing.Area(index);
                var replacement = merged.Find(area => area.AreaId == old.AreaId);
                if (replacement == null)
                {
                    merged.Add(old);
                }
                else if (replacement.Vegetation == null)
                {
                    replacement.Assign(old.Vegetation, replacement.CheckpointIds);
                }
            }

            merged.Sort((first, second) => AreaRoots.Number(first.AreaId).CompareTo(AreaRoots.Number(second.AreaId)));
            return merged;
        }

        private static void AssignCheckpoints(ChapterLayout layout, SplitTarget target)
        {
            var ids = new List<string>[layout.Count];
            foreach (var checkpoint in UnityEngine.Object.FindObjectsByType<Checkpoint>())
            {
                if (checkpoint.gameObject.scene == target.Scene)
                {
                    var area = layout.AreaAt(checkpoint.transform.position, -1);
                    ids[area] ??= new List<string>();
                    ids[area].Add(checkpoint.CheckpointId);
                }
            }

            for (var index = 0; index < layout.Count; index++)
            {
                var area = layout.Area(index);
                area.Assign(area.Vegetation, ids[index] == null ? Array.Empty<string>() : ids[index].ToArray());
            }
        }
    }
}
