using UnityEngine;

namespace ALS.Weapons
{
    public static class BoltRules
    {
        public static float Slope(float heightHere, float heightAhead, float distance, float maxSlope)
        {
            return Mathf.Clamp((heightAhead - heightHere) / distance, -maxSlope, maxSlope);
        }

        public static Vector3 FlightDirection(Vector3 aim, float slope)
        {
            var flat = new Vector3(aim.x, 0f, aim.z).normalized;
            return new Vector3(flat.x, slope, flat.z).normalized;
        }

        public static bool CanPierce(bool isEnemy, bool piercesEnemiesOnly)
        {
            return isEnemy || !piercesEnemiesOnly;
        }

        public static bool IsEnemyFirst(float enemyFraction, float blockerFraction)
        {
            return enemyFraction <= blockerFraction;
        }
    }
}
