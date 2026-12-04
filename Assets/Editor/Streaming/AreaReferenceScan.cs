using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace ALS.Editor.Streaming
{
    public static class AreaReferenceScan
    {
        public static void Run(Scene scene, List<Transform> roots, List<string> log)
        {
            foreach (var root in scene.GetRootGameObjects())
            {
                foreach (var behaviour in root.GetComponentsInChildren<MonoBehaviour>(true))
                {
                    if (behaviour != null)
                    {
                        ScanBehaviour(behaviour, roots, log);
                    }
                }
            }
        }

        private static void ScanBehaviour(MonoBehaviour behaviour, List<Transform> roots, List<string> log)
        {
            var ownerArea = AreaIndex(behaviour.transform, roots);
            var property = new SerializedObject(behaviour).GetIterator();
            while (property.NextVisible(true))
            {
                if (property.propertyType != SerializedPropertyType.ObjectReference)
                {
                    continue;
                }

                var target = TransformOf(property.objectReferenceValue);
                if (target != null && target.gameObject.scene.IsValid() && AreaIndex(target, roots) != ownerArea)
                {
                    log.Add($"WARNING cross-area reference: {behaviour.name}.{property.propertyPath} -> {target.name}");
                }
            }
        }

        private static Transform TransformOf(Object value)
        {
            return value switch
            {
                Component component => component.transform,
                GameObject gameObject => gameObject.transform,
                _ => null,
            };
        }

        private static int AreaIndex(Transform item, List<Transform> roots)
        {
            return roots.FindIndex(root => item.IsChildOf(root));
        }
    }
}
