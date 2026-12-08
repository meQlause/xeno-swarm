using ALS.Core;

namespace ALS.Combat
{
    public static class ElementCombos
    {
        private const float WetShockMultiplier = 1.5f;
        private const float ShatterDamageMultiplier = 2f;

        public static float ShockChainMultiplier(bool isWet)
        {
            return isWet ? WetShockMultiplier : 1f;
        }

        public static float ShatterMultiplier(bool isFrozen, bool isBlast)
        {
            return isFrozen && isBlast ? ShatterDamageMultiplier : 1f;
        }

        public static bool ShouldSpreadFire(bool isOiled, DamageKind kind)
        {
            return isOiled && kind == DamageKind.Fire;
        }
    }
}
