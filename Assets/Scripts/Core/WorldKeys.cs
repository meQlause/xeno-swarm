namespace ALS.Core
{
    public static class WorldKeys
    {
        public const string Barrel = "barrel:";
        public const string Ammo = "ammo:";

        public static string KeyFor(string prefix, string id)
        {
            return string.IsNullOrEmpty(id) ? string.Empty : prefix + id;
        }
    }
}
