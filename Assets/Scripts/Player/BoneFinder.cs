using UnityEngine;

namespace ALS.Player
{
    public static class BoneFinder
    {
        public static Transform Mirror(Transform bone, Transform root)
        {
            if (bone == null || root == null)
            {
                return null;
            }

            var mirror = bone.name.Replace("_R", "_L").Replace(".R", ".L").Replace("Right", "Left");
            return mirror == bone.name ? null : Find(root, mirror);
        }

        public static Transform Find(Transform parent, string targetName)
        {
            for (var index = 0; index < parent.childCount; index++)
            {
                var child = parent.GetChild(index);
                if (child.name == targetName)
                {
                    return child;
                }

                var nested = Find(child, targetName);
                if (nested != null)
                {
                    return nested;
                }
            }

            return null;
        }
    }
}
