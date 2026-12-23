using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace ALS.Editor.Campaign
{
    internal static class CampaignClips
    {
        private const string PreviewPrefix = "__preview__";

        internal static Dictionary<string, AnimationClip> Extract(string fbxPath)
        {
            var clips = new Dictionary<string, AnimationClip>(StringComparer.OrdinalIgnoreCase);
            foreach (var asset in AssetDatabase.LoadAllAssetsAtPath(fbxPath))
            {
                if (asset is AnimationClip clip && !clip.name.StartsWith(PreviewPrefix, StringComparison.Ordinal))
                {
                    var separator = clip.name.LastIndexOf('|');
                    var key = separator >= 0 ? clip.name.Substring(separator + 1) : clip.name;
                    clips[key] = clip;
                }
            }

            return clips;
        }

        internal static AnimationClip Find(Dictionary<string, AnimationClip> clips, string[] aliases)
        {
            for (var index = 0; index < aliases.Length; index++)
            {
                if (clips.TryGetValue(aliases[index], out var clip))
                {
                    return clip;
                }
            }

            using var enumerator = clips.Values.GetEnumerator();
            return enumerator.MoveNext() ? enumerator.Current : null;
        }
    }
}
