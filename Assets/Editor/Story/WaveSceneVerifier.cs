using ALS.Weapons;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace ALS.Editor
{
    public static class WaveSceneVerifier
    {
        private const string ScenePath = "Assets/Scenes/CrashSite.unity";
        private const int GroundLayer = 10;
        private const int GroundMask = 1 << GroundLayer;

        [MenuItem("ALS/Wave/Verify & Ground CrashSite")]
        public static void VerifyAndGround()
        {
            var scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            LogWeaponDirections(scene);
            var fixedCount = GroundFloatingProps(scene);
            if (fixedCount > 0)
            {
                EditorSceneManager.MarkSceneDirty(scene);
                EditorSceneManager.SaveScene(scene, ScenePath);
            }

            Debug.Log($"[VERIFY] Grounded {fixedCount} floating/sunken props in CrashSite");
        }

        private static void LogWeaponDirections(Scene scene)
        {
            var models = FindIn<HeavyModels>(scene);
            if (models == null)
            {
                return;
            }

            LogModelMuzzle(models.transform, "SidearmPistol");
            LogModelMuzzle(models.transform, "rifle");
        }

        private static void LogModelMuzzle(Transform root, string childName)
        {
            var child = root.Find(childName);
            if (child == null)
            {
                return;
            }

            var muzzle = FindChild(child, "Muzzle");
            var dir = muzzle != null ? (muzzle.position - child.position).normalized : child.forward;
            Debug.Log($"[VERIFY] {childName} worldFwd={child.forward} muzzleDir={dir}");
        }

        private static int GroundFloatingProps(Scene scene)
        {
            var fixedCount = 0;
            foreach (var root in scene.GetRootGameObjects())
            {
                if (!IsPropContainer(root.name))
                {
                    continue;
                }

                for (var index = 0; index < root.transform.childCount; index++)
                {
                    if (TrySnapProp(root.transform.GetChild(index)))
                    {
                        fixedCount++;
                    }
                }
            }

            return fixedCount;
        }

        private static bool IsPropContainer(string name) =>
            name == "Cover" || name == "PropField" || name == "Props" || name == "Environment" || name == "Vegetation";

        private static bool TrySnapProp(Transform prop)
        {
            if (!prop.gameObject.activeInHierarchy || prop.gameObject.layer == GroundLayer)
            {
                return false;
            }

            if (!TryMeasure(prop, out var bounds))
            {
                return false;
            }

            var origin = new Vector3(bounds.center.x, bounds.max.y + 8f, bounds.center.z);
            if (!Physics.Raycast(origin, Vector3.down, out var hit, 30f, GroundMask))
            {
                return false;
            }

            var delta = bounds.min.y - hit.point.y;
            if (delta <= 0.12f && delta >= -0.45f)
            {
                return false;
            }

            prop.position += Vector3.down * delta;
            EditorUtility.SetDirty(prop);
            Debug.Log($"[VERIFY] Snapped {prop.name} by {-delta:F2}m (was delta={delta:F2}m)");
            return true;
        }

        private static bool TryMeasure(Transform prop, out Bounds bounds)
        {
            var renderers = prop.GetComponentsInChildren<MeshRenderer>(false);
            bounds = default;
            if (renderers.Length == 0)
            {
                return false;
            }

            bounds = renderers[0].bounds;
            for (var index = 1; index < renderers.Length; index++)
            {
                bounds.Encapsulate(renderers[index].bounds);
            }

            return true;
        }

        private static Transform FindChild(Transform parent, string targetName)
        {
            for (var index = 0; index < parent.childCount; index++)
            {
                var child = parent.GetChild(index);
                if (child.name == targetName)
                {
                    return child;
                }

                var nested = FindChild(child, targetName);
                if (nested != null)
                {
                    return nested;
                }
            }

            return null;
        }

        private static TComponent FindIn<TComponent>(Scene scene)
            where TComponent : Component
        {
            foreach (var root in scene.GetRootGameObjects())
            {
                var found = root.GetComponentInChildren<TComponent>(true);
                if (found != null)
                {
                    return found;
                }
            }

            return null;
        }
    }
}
