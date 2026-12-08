namespace ALS.Core
{
    public readonly struct ItemDrop
    {
        public ItemDrop(ItemKind kind, int amount, string loreId)
        {
            Kind = kind;
            Amount = amount;
            LoreId = loreId ?? string.Empty;
        }

        public ItemKind Kind { get; }

        public int Amount { get; }

        public string LoreId { get; }

        public bool IsNone => Kind == ItemKind.None;
    }
}
