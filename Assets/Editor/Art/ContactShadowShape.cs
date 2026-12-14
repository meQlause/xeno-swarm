using UnityEngine;

namespace ALS.Editor.Art
{
    public static class ContactShadowShape
    {
        private const float CoreSoftness = 1.6f;

        public static float AlphaAt(float normalizedRadius)
        {
            var inside = Mathf.Clamp01(1f - normalizedRadius);
            var eased = inside * inside * (3f - (2f * inside));
            return Mathf.Pow(eased, CoreSoftness);
        }

        public static float DiameterFor(Vector3 boundsSize, float padding) =>
            (boundsSize.x + boundsSize.z) * 0.5f * padding;
    }
}
