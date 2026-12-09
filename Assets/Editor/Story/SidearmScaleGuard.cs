using System;
using UnityEngine;

namespace ALS.Editor
{
    internal static class SidearmScaleGuard
    {
        private const float TargetPistolLength = 0.35f;
        private const float MinPistolWorldSize = 0.15f;
        private const float MaxPistolWorldSize = 0.7f;

        public static void NormalizeAndValidate(GameObject visual)
        {
            var initialSize = MeasureMaxSize(visual);
            if (initialSize <= 0.0001f)
            {
                throw new InvalidOperationException("SidearmPistol has zero bounds.");
            }

            visual.transform.localScale *= TargetPistolLength / initialSize;
            var finalSize = MeasureMaxSize(visual);
            if (finalSize < MinPistolWorldSize || finalSize > MaxPistolWorldSize)
            {
                throw new InvalidOperationException(
                    $"SidearmPistol world bounds {finalSize:F3}m outside [{MinPistolWorldSize}, {MaxPistolWorldSize}]m."
                );
            }
        }

        private static float MeasureMaxSize(GameObject visual)
        {
            var renderers = visual.GetComponentsInChildren<Renderer>(true);
            if (renderers.Length == 0)
            {
                throw new InvalidOperationException("SidearmPistol has no renderers.");
            }

            var bounds = renderers[0].bounds;
            for (var index = 1; index < renderers.Length; index++)
            {
                bounds.Encapsulate(renderers[index].bounds);
            }

            return Mathf.Max(bounds.size.x, Mathf.Max(bounds.size.y, bounds.size.z));
        }
    }
}
