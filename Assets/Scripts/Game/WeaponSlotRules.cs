namespace ALS.Game
{
    public static class WeaponSlotRules
    {
        public static bool IsShown(bool isLocked)
        {
            return !isLocked;
        }
    }
}
