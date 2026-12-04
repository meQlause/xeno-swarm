using System;
using System.Collections.Generic;
using ALS.Core;

namespace ALS.Progression
{
    public class UpgradeLedger
    {
        private readonly Dictionary<string, int[]> _costs = new Dictionary<string, int[]>();
        private readonly StoryInventory _inventory;
        private readonly Wallet _wallet;

        public UpgradeLedger(IEnumerable<UpgradeTrackDef> tracks, StoryInventory inventory, Wallet wallet)
        {
            foreach (var track in tracks)
            {
                _costs[track.TrackId] = track.Costs;
            }

            _inventory = inventory;
            _wallet = wallet;
        }

        public event Action Changed;

        public int Tier(string trackId)
        {
            var count = 0;
            foreach (var owned in _inventory.Upgrades)
            {
                count += owned == trackId ? 1 : 0;
            }

            return Math.Min(count, _costs[trackId].Length);
        }

        public bool AreMaxed(IEnumerable<string> trackIds)
        {
            foreach (var trackId in trackIds)
            {
                if (!IsMaxed(trackId))
                {
                    return false;
                }
            }

            return true;
        }

        public bool IsMaxed(string trackId)
        {
            return Tier(trackId) >= _costs[trackId].Length;
        }

        public int NextCost(string trackId)
        {
            return IsMaxed(trackId) ? 0 : _costs[trackId][Tier(trackId)];
        }

        public bool TryBuy(string trackId)
        {
            if (
                !_costs.ContainsKey(trackId)
                || IsMaxed(trackId)
                || !_wallet.TrySpend(Currency.Scrap, NextCost(trackId))
            )
            {
                return false;
            }

            _inventory.Upgrades.Add(trackId);
            Changed?.Invoke();
            return true;
        }
    }
}
