namespace ALS.Weapons
{
    public static class HeavyPickupRules
    {
        public static bool IsArmed(bool wasArmed, float distance, float rearmDistance)
        {
            return wasArmed || distance > rearmDistance;
        }

        public static bool IsTouching(bool isArmed, float distance, float contactDistance)
        {
            return isArmed && distance <= contactDistance;
        }
    }
}
