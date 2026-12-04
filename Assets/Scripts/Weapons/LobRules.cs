using UnityEngine;

namespace ALS.Weapons
{
    public static class LobRules
    {
        public static Vector3 LaunchVelocity(Vector3 aim, float range, float seconds, float gravity)
        {
            var flat = new Vector3(aim.x, 0f, aim.z).normalized;
            return (flat * (range / seconds)) + (Vector3.up * (0.5f * gravity * seconds));
        }
    }
}
