using System.Collections.Generic;
using ALS.Core;
using ALS.Progression;
using ALS.UI;

namespace ALS.Game
{
    public class SkillScreenPresenter
    {
        private const string MedkitRowId = "medkit";
        private const string MedkitTitle = "Medkit";

        private readonly SkillTreeScreen _screen;
        private readonly StoryDefinitions _defs;
        private readonly StoryLedgers _ledgers;
        private readonly SkillNodeData[] _nodes;
        private readonly UpgradeRowData[] _rows;
        private readonly StatModifiers _stats;

        public SkillScreenPresenter(
            SkillTreeScreen screen,
            StoryDefinitions defs,
            StoryLedgers ledgers,
            StatModifiers stats
        )
        {
            _screen = screen;
            _defs = defs;
            _ledgers = ledgers;
            _stats = stats;
            _nodes = BuildNodes(defs.Tree.Nodes);
            _rows = BuildRows(defs.Tracks, defs.Economy.MedkitMax);
            screen.Build(_nodes, BuildLinks(defs.Tree));
            screen.UnlockRequested += id => _ledgers.Skills.TryUnlock(id);
            screen.UpgradeRequested += OnUpgradeRequested;
            screen.RespecRequested += () => _ledgers.Skills.Respec();
            screen.ActivePicked += OnActivePicked;
            ledgers.Wallet.Changed += (_, _) => Refresh();
            ledgers.Skills.Changed += Refresh;
            ledgers.Upgrades.Changed += Refresh;
            ledgers.Medkits.Changed += Refresh;
        }

        public void Refresh()
        {
            foreach (var data in _nodes)
            {
                data.State = _ledgers.Skills.StateOf(data.NodeId);
            }

            for (var index = 0; index < _defs.Tracks.Length; index++)
            {
                var track = _defs.Tracks[index];
                _rows[index].Tier = _ledgers.Upgrades.Tier(track.TrackId);
                _rows[index].NextCost = _ledgers.Upgrades.NextCost(track.TrackId);
            }

            var medkits = _ledgers.Medkits;
            _rows[_defs.Tracks.Length].Tier = medkits.Count;
            _rows[_defs.Tracks.Length].NextCost = medkits.Price;

            _screen.Refresh(_rows, _ledgers.Wallet.Balance(Currency.Ember), _ledgers.Wallet.Balance(Currency.Scrap));
            RefreshActivePicker();
        }

        private static SkillNodeData[] BuildNodes(SkillNode[] nodes)
        {
            var data = new SkillNodeData[nodes.Length];
            for (var index = 0; index < nodes.Length; index++)
            {
                data[index] = new SkillNodeData
                {
                    NodeId = nodes[index].NodeId,
                    Title = nodes[index].Title,
                    Description = nodes[index].Description,
                    Cost = nodes[index].EmberCost,
                    Branch = nodes[index].Branch,
                    Position = nodes[index].Position,
                };
            }

            return data;
        }

        private static UpgradeRowData[] BuildRows(WeaponUpgradeTrack[] tracks, int medkitMax)
        {
            var rows = new UpgradeRowData[tracks.Length + 1];
            rows[tracks.Length] = new UpgradeRowData
            {
                TrackId = MedkitRowId,
                Title = MedkitTitle,
                TierCount = medkitMax,
            };
            for (var index = 0; index < tracks.Length; index++)
            {
                rows[index] = new UpgradeRowData
                {
                    TrackId = tracks[index].TrackId,
                    Title = tracks[index].Title,
                    TierCount = tracks[index].TierCount,
                };
            }

            return rows;
        }

        private static SkillLinkData[] BuildLinks(SkillTree tree)
        {
            var indices = new Dictionary<SkillNode, int>();
            for (var index = 0; index < tree.Nodes.Length; index++)
            {
                indices[tree.Nodes[index]] = index;
            }

            var links = new SkillLinkData[tree.Links.Length];
            for (var index = 0; index < links.Length; index++)
            {
                links[index] = new SkillLinkData(indices[tree.Links[index].First], indices[tree.Links[index].Second]);
            }

            return links;
        }

        private void RefreshActivePicker()
        {
            var hasShockwave = _stats.IsActive(UpgradeEffect.Shockwave);
            var hasEcho = _stats.IsActive(UpgradeEffect.Echo);
            var equipped = ActiveSlot.Resolve(_ledgers.Inventory.ActiveSkill, hasShockwave, hasEcho);
            _screen.ShowActivePicker(hasShockwave && hasEcho, equipped == ActiveKind.Echo ? 1 : 0);
        }

        private void OnUpgradeRequested(string trackId)
        {
            if (trackId == MedkitRowId)
            {
                _ledgers.Medkits.TryBuy();
                return;
            }

            _ledgers.Upgrades.TryBuy(trackId);
        }

        private void OnActivePicked(int index)
        {
            _ledgers.Inventory.ActiveSkill = index == 1 ? ActiveKind.Echo : ActiveKind.Shockwave;
            RefreshActivePicker();
        }
    }
}
