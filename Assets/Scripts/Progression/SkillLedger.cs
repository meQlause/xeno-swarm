using System;
using ALS.Core;

namespace ALS.Progression
{
    public class SkillLedger
    {
        private readonly SkillGraph _graph;
        private readonly StoryInventory _inventory;
        private readonly Wallet _wallet;

        public SkillLedger(SkillGraph graph, StoryInventory inventory, Wallet wallet)
        {
            _graph = graph;
            _inventory = inventory;
            _wallet = wallet;
        }

        public event Action Changed;

        public bool IsOwned(string id)
        {
            return id == _graph.RootId || _inventory.Skills.Contains(id);
        }

        public SkillState StateOf(string id)
        {
            if (IsOwned(id))
            {
                return SkillState.Owned;
            }

            return CanUnlock(id) ? SkillState.Available : SkillState.Locked;
        }

        public bool CanUnlock(string id)
        {
            return _graph.Contains(id) && !IsOwned(id) && IsReachable(id);
        }

        public bool TryUnlock(string id)
        {
            if (!CanUnlock(id) || !_wallet.TrySpend(Currency.Ember, _graph.Cost(id)))
            {
                return false;
            }

            _inventory.Skills.Add(id);
            Changed?.Invoke();
            return true;
        }

        public int Respec()
        {
            var refund = 0;
            foreach (var id in _inventory.Skills)
            {
                refund += _graph.Contains(id) ? _graph.Cost(id) : 0;
            }

            _inventory.Skills.Clear();
            _wallet.Add(Currency.Ember, refund);
            Changed?.Invoke();
            return refund;
        }

        private bool IsReachable(string id)
        {
            var needed = 0;
            var owned = 0;
            foreach (var neighbour in _graph.Neighbours(id))
            {
                var bit = 1 << (int)_graph.Branch(neighbour);
                needed |= bit;
                owned |= IsOwned(neighbour) ? bit : 0;
            }

            return _graph.Branch(id) == SkillBranch.Hybrid ? needed == owned : owned != 0;
        }
    }
}
