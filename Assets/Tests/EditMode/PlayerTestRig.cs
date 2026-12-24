using System.Collections.Generic;
using ALS.Player;
using UnityEditor;
using UnityEngine;

namespace ALS.Tests.EditMode
{
    public static class PlayerTestRig
    {
        private static readonly (string Name, string Parent, Vector3 Position)[] _bones =
        {
            ("hips", null, new Vector3(0f, 0.9f, 0f)),
            ("upper_leg.R", "hips", new Vector3(0.15f, 0.85f, 0f)),
            ("lower_leg.R", "upper_leg.R", new Vector3(0.15f, 0.45f, 0.03f)),
            ("foot.R", "lower_leg.R", new Vector3(0.15f, 0.1f, 0f)),
            ("upper_leg.L", "hips", new Vector3(-0.15f, 0.85f, 0f)),
            ("lower_leg.L", "upper_leg.L", new Vector3(-0.15f, 0.45f, 0.03f)),
            ("foot.L", "lower_leg.L", new Vector3(-0.15f, 0.1f, 0f)),
            ("spine", "hips", new Vector3(0f, 1.05f, 0f)),
            ("chest", "spine", new Vector3(0f, 1.25f, 0f)),
            ("neck", "chest", new Vector3(0f, 1.55f, 0f)),
            ("upper_arm.R", "chest", new Vector3(0.3f, 1.45f, 0f)),
            ("lower_arm.R", "upper_arm.R", new Vector3(0.35f, 1.2f, 0.1f)),
            ("hand.R", "lower_arm.R", new Vector3(0.2f, 1.3f, 0.35f)),
            ("upper_arm.L", "chest", new Vector3(-0.3f, 1.45f, 0f)),
            ("lower_arm.L", "upper_arm.L", new Vector3(-0.35f, 1.2f, 0.1f)),
            ("hand.L", "lower_arm.L", new Vector3(-0.05f, 1.3f, 0.35f)),
        };

        public static PlayerFeelData CreateFeel(ICollection<Object> created)
        {
            var feel = Track(ScriptableObject.CreateInstance<PlayerFeelData>(), created);
            var serialized = new SerializedObject(feel);
            serialized.FindProperty("_glide").objectReferenceValue = Track(
                ScriptableObject.CreateInstance<GlideData>(),
                created
            );
            serialized.FindProperty("_run").objectReferenceValue = Track(
                ScriptableObject.CreateInstance<RunData>(),
                created
            );
            serialized.ApplyModifiedPropertiesWithoutUndo();
            return feel;
        }

        public static void AddBones(Transform root)
        {
            foreach (var (name, parent, position) in _bones)
            {
                var bone = new GameObject(name).transform;
                bone.SetParent(parent == null ? root : BoneFinder.Find(root, parent), false);
                bone.position = root.TransformPoint(position);
            }
        }

        private static TAsset Track<TAsset>(TAsset asset, ICollection<Object> created)
            where TAsset : Object
        {
            created.Add(asset);
            return asset;
        }
    }
}
