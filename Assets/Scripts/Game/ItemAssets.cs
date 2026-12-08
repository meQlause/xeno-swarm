using ALS.Map;

namespace ALS.Game
{
    public readonly struct ItemAssets
    {
        public ItemAssets(ItemPickupField field, LootTuning tuning, PropData blastData)
        {
            Field = field;
            Tuning = tuning;
            BlastData = blastData;
        }

        public ItemPickupField Field { get; }

        public LootTuning Tuning { get; }

        public PropData BlastData { get; }
    }
}
