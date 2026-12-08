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

        private static readonly TrackKind[] _kinds =
        {
            new TrackKind
            {
                Stat = "damage",
                Title = "Damage",
                Effect = UpgradeEffect.Damage,
                Amount = 0.15f,
                CostShare = 1f,
            },
            new TrackKind
            {
                Stat = "fire_rate",
                Title = "Fire Rate",
                Effect = UpgradeEffect.FireRate,
                Amount = 0.1f,
                CostShare = 1f,
            },
            new TrackKind
            {
                Stat = "ammo",
                Title = "Ammo Capacity",
                Effect = UpgradeEffect.AmmoCapacity,
                Amount = 0.25f,
                CostShare = AmmoCostShare,
            },
        };

        public static Object[] Build()
        {
            var tracks = new System.Collections.Generic.List<Object>
            {
                Load("TrackPlasmaDamage"),
                Load("TrackCycleRate"),
                Load("TrackHeatSink"),
            };
            foreach (var spec in HeavySpecsExtra.Combined())
            {
                foreach (var kind in _kinds)
                {
                    tracks.Add(Build(spec, kind));
                }
            }

            return tracks.ToArray();
        }

        private static Object Load(string name)
        {
            return AssetDatabase.LoadAssetAtPath<WeaponUpgradeTrack>(Folder + "/" + name + ".asset");
        }

        private static Object Build(HeavySpec spec, TrackKind kind)
        {
            var stat = kind.Stat;
            var name = "Track" + spec.WeaponId + stat;
            var path = Folder + "/" + name + ".asset";
            var track = WeaponDataBuilder.Ensure(path, ScriptableObject.CreateInstance<WeaponUpgradeTrack>);
            var serialized = new SerializedObject(track);
            serialized.FindProperty("_id").stringValue = spec.WeaponId + "." + stat;
            serialized.FindProperty("_weaponId").stringValue = spec.WeaponId;
            serialized.FindProperty("_title").stringValue = kind.Title;
            serialized.FindProperty("_effect").enumValueIndex = (int)kind.Effect;
            var costs = serialized.FindProperty("_scrapCosts");
            var amounts = serialized.FindProperty("_amounts");
            costs.arraySize = spec.TrackCosts.Length;
            amounts.arraySize = spec.TrackCosts.Length;
            for (var tier = 0; tier < spec.TrackCosts.Length; tier++)
            {
                var steps = Mathf.RoundToInt(spec.TrackCosts[tier] * kind.CostShare / CostStep);
                costs.GetArrayElementAtIndex(tier).intValue = steps * CostStep;
                amounts.GetArrayElementAtIndex(tier).floatValue = kind.Amount;
            }

            serialized.ApplyModifiedPropertiesWithoutUndo();
            return track;
        }

        private struct TrackKind
        {
            public string Stat { get; set; }

            public string Title { get; set; }

            public UpgradeEffect Effect { get; set; }

            public float Amount { get; set; }

            public float CostShare { get; set; }
        }
    }
}
