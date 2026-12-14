using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace ALS.Editor.Art
{
    internal static class UrpVolumeUpgrader
    {
        private const string DataFolder = "Assets/Data";
        private const string FallbackVolumePath = "Assets/Settings/SampleSceneProfile.asset";

        internal static void UpgradeAll()
        {
            var paths = new HashSet<string> { FallbackVolumePath };
            foreach (var guid in AssetDatabase.FindAssets("t:VolumeProfile", new[] { DataFolder }))
            {
                paths.Add(AssetDatabase.GUIDToAssetPath(guid));
            }

            foreach (var path in paths)
            {
                var profile = AssetDatabase.LoadAssetAtPath<VolumeProfile>(path);
                if (profile != null)
                {
                    UpgradeProfile(profile);
                }
            }
        }

        private static void UpgradeProfile(VolumeProfile profile)
        {
            var tonemapping = EnsureComponent<Tonemapping>(profile);
            tonemapping.active = true;
            SetOverride(tonemapping.mode, TonemappingMode.ACES);

            var bloom = EnsureComponent<Bloom>(profile);
            bloom.active = true;
            SetOverride(bloom.threshold, 1.05f);
            SetOverride(bloom.intensity, 0.35f);
            SetOverride(bloom.scatter, 0.65f);

            var vignette = EnsureComponent<Vignette>(profile);
            vignette.active = true;
            SetOverride(vignette.intensity, 0.22f);

            EditorUtility.SetDirty(profile);
        }

        private static TComponent EnsureComponent<TComponent>(VolumeProfile profile)
            where TComponent : VolumeComponent
        {
            if (profile.TryGet(out TComponent component))
            {
                return component;
            }

            return profile.Add<TComponent>(true);
        }

        private static void SetOverride<TValue>(VolumeParameter<TValue> parameter, TValue value)
        {
            parameter.overrideState = true;
            parameter.value = value;
        }
    }
}
