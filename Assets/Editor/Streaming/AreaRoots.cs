using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace ALS.Editor.Streaming
{
    public static class AreaRoots
    {
        public const string MapSuffix = "_Map";

        private static readonly Regex _areaName = new Regex("^A(\\d+)$");

        public static Transform FindMap(Scene scene)
        {
            foreach (var root in scene.GetRootGameObjects())
            {
                if (root.name.EndsWith(MapSuffix))
                {
                    return root.transform;
                }
            }

            return null;
        }

        public static List<Transform> Find(Transform map)
        {
            var found = new List<Transform>();
            foreach (Transform child in map)
            {
                if (_areaName.IsMatch(child.name))
                {
                    found.Add(child);
                }
            }

            found.Sort((first, second) => Number(first.name).CompareTo(Number(second.name)));
            return found;
        }

        public static int Number(string areaId)
        {
            var match = _areaName.Match(areaId);
            return match.Success ? int.Parse(match.Groups[1].Value) : int.MaxValue;
        }

        public static Rect Bounds(Transform root)
        {
            var renderers = root.GetComponentsInChildren<Renderer>();
            if (renderers.Length == 0)
            {
                return new Rect(root.position.x, root.position.z, 0f, 0f);
            }

            var bounds = renderers[0].bounds;
            foreach (var renderer in renderers)
            {
                bounds.Encapsulate(renderer.bounds);
            }

            return Rect.MinMaxRect(bounds.min.x, bounds.min.z, bounds.max.x, bounds.max.z);
        }
    }
}
