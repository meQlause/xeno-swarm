namespace ALS.Weapons
{
    public readonly struct HeavyStack
    {
        public HeavyStack(string id, int magazine, int reserve)
        {
            Id = id;
            Magazine = magazine;
            Reserve = reserve;
        }

        public string Id { get; }

        public int Magazine { get; }

        public int Reserve { get; }

        public bool HasWeapon => !string.IsNullOrEmpty(Id);
    }
}
