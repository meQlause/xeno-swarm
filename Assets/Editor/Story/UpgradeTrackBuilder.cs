using ALS.Core;
using ALS.Progression;
using UnityEditor;
using UnityEngine;

namespace ALS.Editor
{
    public static class UpgradeTrackBuilder
    {
        private const string Folder = "Assets/Data/Progression/Story/Upgrades";
        private const float AmmoCostShare = 0.75f;
        private const int CostStep = 5;

        public static Object[] Build()
        {
            var tracks = new System.Collections.Generic.List<Object>
            {
                Load("TrackPlasmaDamage"),
                Load("TrackCycleRate"),
                Load("TrackHeatSink"),
            };
            foreach (var spec in HeavySpecs.All)
            {
                tracks.Add(Build(spec, "damage", "Damage", UpgradeEffect.Damage, 0.15f, 1f));
                tracks.Add(Build(spec, "fire_rate", "Fire Rate", UpgradeEffect.FireRate, 0.1f, 1f));
                tracks.Add(Build(spec, "ammo", "Ammo Capacity", UpgradeEffect.AmmoCapacity, 0.25f, AmmoCostShare));
            }

            return tracks.ToArray();
        }

        private static Object Load(string name)
        {
            return AssetDatabase.LoadAssetAtPath<WeaponUpgradeTrack>(Folder + "/" + name + ".asset");
        }

        private static Object Build(
            HeavySpec spec,
            string stat,
            string title,
            UpgradeEffect effect,
            float amount,
            float costShare
        )
        {
            var name = "Track" + spec.Id + stat;
            var path = Folder + "/" + name + ".asset";
            var track = WeaponDataBuilder.Ensure(path, ScriptableObject.CreateInstance<WeaponUpgradeTrack>);
            var serialized = new SerializedObject(track);
            serialized.FindProperty("_id").stringValue = spec.Id + "." + stat;
            serialized.FindProperty("_weaponId").stringValue = spec.Id;
            serialized.FindProperty("_title").stringValue = title;
            serialized.FindProperty("_effect").enumValueIndex = (int)effect;
            var costs = serialized.FindProperty("_scrapCosts");
            var amounts = serialized.FindProperty("_amounts");
            costs.arraySize = spec.TrackCosts.Length;
            amounts.arraySize = spec.TrackCosts.Length;
            for (var tier = 0; tier < spec.TrackCosts.Length; tier++)
            {
                var steps = Mathf.RoundToInt(spec.TrackCosts[tier] * costShare / CostStep);
                costs.GetArrayElementAtIndex(tier).intValue = steps * CostStep;
                amounts.GetArrayElementAtIndex(tier).floatValue = amount;
            }

            serialized.ApplyModifiedPropertiesWithoutUndo();
            return track;
        }
    }
}
