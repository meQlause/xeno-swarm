using ALS.Core;
using UnityEngine;

namespace ALS.UI
{
    public readonly struct CardData
    {
        public CardData(string title, string description, Sprite icon, Rarity rarity)
        {
            Title = title;
            Description = description;
            Icon = icon;
            Rarity = rarity;
        }

        public string Title { get; }
        public string Description { get; }
        public Sprite Icon { get; }
        public Rarity Rarity { get; }
    }
}
