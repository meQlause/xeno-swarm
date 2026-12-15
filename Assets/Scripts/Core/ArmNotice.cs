namespace ALS.Core
{
    public readonly struct ArmNotice
    {
        public ArmNotice(ArmKind kind, int weaponIndex)
        {
            Kind = kind;
            WeaponIndex = weaponIndex;
        }

        public ArmKind Kind { get; }

        public int WeaponIndex { get; }
    }
}
