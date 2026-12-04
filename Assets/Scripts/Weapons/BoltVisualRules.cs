using UnityEngine;

namespace ALS.Weapons
{
    public static class BoltVisualRules
    {
        public static float Drop(float startDrop, float travelled, float easeDistance)
        {
            return startDrop * (1f - Mathf.Clamp01(travelled / easeDistance));
        }
    }
}
