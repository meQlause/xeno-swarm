using ALS.Progression;

namespace ALS.Game
{
    public readonly struct LootFields
    {
        public LootFields(PickupField scrap, PickupField ember, HealPickupField heal, ItemPickupField items)
        {
            Scrap = scrap;
            Ember = ember;
            Heal = heal;
            Items = items;
        }

        public PickupField Scrap { get; }

        public PickupField Ember { get; }

        public HealPickupField Heal { get; }

        public ItemPickupField Items { get; }
    }
}
