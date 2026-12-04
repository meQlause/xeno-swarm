namespace ALS.Weapons
{
    public readonly struct HeavyStack
    {
        public HeavyStack(string id, int magazine, int reserve)
        {
            WeaponId = id;
            Magazine = magazine;
            Reserve = reserve;
        }

        public string WeaponId { get; }

        public int Magazine { get; }

        public int Reserve { get; }

        public bool HasWeapon => !string.IsNullOrEmpty(WeaponId);
    }
}
