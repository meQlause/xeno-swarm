using System;
using UnityEngine;

namespace ALS.Weapons
{
    public static class ReloadClipRules
    {
        private const string ClipSuffix = "Reload";

        public static bool IsReloadClip(string clipName) => clipName.EndsWith(ClipSuffix, StringComparison.Ordinal);

        public static float Speed(float clipSeconds, float reloadSeconds) =>
            clipSeconds > 0f && reloadSeconds > 0f ? clipSeconds / reloadSeconds : 1f;

        public static float FindSeconds(AnimationClip[] clips)
        {
            var index = Array.FindIndex(clips, clip => IsReloadClip(clip.name));
            return index >= 0 ? clips[index].length : 0f;
        }
    }
}
