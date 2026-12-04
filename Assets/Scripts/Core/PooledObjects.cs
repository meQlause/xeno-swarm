using UnityEngine;

namespace ALS.Core
{
    public static class PooledObjects
    {
        public static void Destroy(Component pooled)
        {
            if (pooled != null)
            {
                Object.Destroy(pooled.gameObject);
            }
        }
    }
}
