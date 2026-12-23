namespace ALS.Core
{
    public readonly struct ShotNotice
    {
        public const int NoWeapon = byte.MaxValue;

        public ShotNotice(ShotRequest request, int weaponIndex)
        {
            Request = request;
            WeaponIndex = weaponIndex;
        }

        public ShotRequest Request { get; }

        public int WeaponIndex { get; }
    }
}
