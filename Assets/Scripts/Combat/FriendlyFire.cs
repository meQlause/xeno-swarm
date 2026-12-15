namespace ALS.Combat
{
    public static class FriendlyFire
    {
        public static bool Blocks(DamageTeam source, bool isHolderProtected)
        {
            return isHolderProtected && source == DamageTeam.Players;
        }
    }
}
