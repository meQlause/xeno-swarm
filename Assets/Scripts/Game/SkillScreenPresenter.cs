using System.Collections.Generic;
using ALS.Core;
using ALS.Progression;
using ALS.UI;

namespace ALS.Game
{
    public class SkillScreenPresenter
    {
        private readonly SkillTreeScreen _screen;
        private readonly StoryLedgers _ledgers;
        private readonly SkillNodeData[] _nodes;
        private readonly WeaponPagePresenter _weapons;
        private readonly StatModifiers _stats;

        public SkillScreenPresenter(
            SkillTreeScreen screen,
            StoryDefinitions defs,
            StoryLedgers ledgers,
            StatModifiers stats
        )
        {
            _screen = screen;
            _ledgers = ledgers;
            _stats = stats;
            _nodes = BuildNodes(defs.Tree.Nodes);
            _weapons = new WeaponPagePresenter(defs, ledgers);
            screen.Build(_nodes, BuildLinks(defs.Tree));
            screen.UnlockRequested += id => _ledgers.Skills.TryUnlock(id);
            screen.UpgradeRequested += OnUpgradeRequested;
            screen.RespecRequested += () => _ledgers.Skills.Respec();
            screen.WeaponPicked += OnWeaponPicked;
            screen.WeaponActionPressed += OnWeaponAction;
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

            _screen.Refresh(
                _weapons.Build(),
                _ledgers.Wallet.Balance(Currency.Ember),
                _ledgers.Wallet.Balance(Currency.Scrap)
            );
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
            if (trackId == WeaponPagePresenter.MedkitRowId)
            {
                _ledgers.Medkits.TryBuy();
                return;
            }

            _ledgers.Upgrades.TryBuy(trackId);
        }

        private void OnWeaponPicked(int index)
        {
            _weapons.Select(index);
            Refresh();
        }

        private void OnWeaponAction()
        {
            _weapons.Act();
            Refresh();
        }

        private void OnActivePicked(int index)
        {
            _ledgers.Inventory.ActiveSkill = index == 1 ? ActiveKind.Echo : ActiveKind.Shockwave;
            RefreshActivePicker();
        }
    }
}
