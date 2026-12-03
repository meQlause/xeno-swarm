namespace ALS.Enemies
{
    public readonly struct HpSettings
    {
        public HpSettings(float baseHp, float growth)
        {
            BaseHp = baseHp;
            Growth = growth;
        }

        public float BaseHp { get; }

        public float Growth { get; }
    }
}
