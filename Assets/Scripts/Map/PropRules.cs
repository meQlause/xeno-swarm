using ALS.Core;
using UnityEngine;

namespace ALS.Map
{
    public static class PropRules
    {
        public static bool IsDamaged(int current, int max, float fraction)
        {
            return current <= max * fraction;
        }

        public static bool BlastsEnemies(PropAuthority authority)
        {
            return authority != PropAuthority.Client;
        }

        public static bool BlastsPlayers(PropAuthority authority)
        {
            return authority == PropAuthority.Offline;
        }

        public static bool IsWithin(Vector3 center, Vector3 point, float radius)
        {
            var offset = point - center;
            offset.y = 0f;
            return offset.sqrMagnitude <= radius * radius;
        }
    }
}
