namespace ALS.Progression
{
    public readonly struct UpgradeTrackDef
    {
        public UpgradeTrackDef(string id, int[] costs)
        {
            TrackId = id;
            Costs = costs;
        }

        public string TrackId { get; }

        public int[] Costs { get; }
    }
}
