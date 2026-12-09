using System;
using System.Collections.Generic;
using ALS.Core;
using ALS.Progression;
using ALS.UI;
using ALS.Weapons;

namespace ALS.Game
{
    public class WeaponPagePresenter
    {
        public const string MedkitRowId = "medkit";
        private const string MedkitTitle = "Medkit";

        private readonly StoryDefinitions _defs;
        private readonly StoryLedgers _ledgers;
        private readonly Dictionary<string, UpgradeRowData[]> _rows = new Dictionary<string, UpgradeRowData[]>();
        private readonly List<string> _ids = new List<string>();
        private readonly WeaponPageData _page = new WeaponPageData { Panel = new WeaponPanelData() };
        private string _selectedId = WeaponIds.Pistol;

        public WeaponPagePresenter(StoryDefinitions defs, StoryLedgers ledgers)
        {
            _defs = defs;
            _ledgers = ledgers;
            foreach (var track in defs.Tracks)
            {
                _rows[track.WeaponId] = BuildRows(defs, track.WeaponId);
            }
        }

        public void Select(int index)
        {
            if (index >= 0 && index < _ids.Count)
            {
                _selectedId = _ids[index];
            }
        }

        public void Act()
        {
            if (_selectedId == WeaponIds.Pistol || _selectedId == _ledgers.Loadout.HeavyId)
            {
                _ledgers.Shop.TryRefill(_selectedId);
            }
            else
            {
                _ledgers.Shop.TryBuy(_selectedId);
            }
        }

        public WeaponPageData Build()
        {
            RebuildTabs();
            _page.Selected = _ids.IndexOf(_selectedId);
            _page.Rows = _rows.TryGetValue(_selectedId, out var rows) ? rows : Array.Empty<UpgradeRowData>();
            foreach (var row in _page.Rows)
            {
                var isMedkit = row.TrackId == MedkitRowId;
                row.Tier = isMedkit ? _ledgers.Medkits.Count : _ledgers.Upgrades.Tier(row.TrackId);
                row.NextCost = isMedkit ? _ledgers.Medkits.Price : _ledgers.Upgrades.NextCost(row.TrackId);
            }

            FillPanel(_page.Panel);
            return _page;
        }

        private static UpgradeRowData[] BuildRows(StoryDefinitions defs, string weaponId)
        {
            var rows = new List<UpgradeRowData>();
            foreach (var track in defs.Tracks)
            {
                if (track.WeaponId == weaponId)
                {
                    rows.Add(
                        new UpgradeRowData
                        {
                            TrackId = track.TrackId,
                            Title = track.Title,
                            TierCount = track.TierCount,
                        }
                    );
                }
            }

            rows.Add(
                new UpgradeRowData
                {
                    TrackId = MedkitRowId,
                    Title = MedkitTitle,
                    TierCount = defs.Economy.MedkitMax,
                }
            );
            return rows.ToArray();
        }

        private void RebuildTabs()
        {
            _ids.Clear();
            var titles = new List<WeaponTabData> { new WeaponTabData { Title = _defs.Catalog.PistolTitle } };
            _ids.Add(WeaponIds.Pistol);
            foreach (var heavy in _defs.Catalog.Heavies)
            {
                if (_ledgers.Shop.IsAvailable(heavy))
                {
                    _ids.Add(heavy.WeaponId);
                    titles.Add(new WeaponTabData { Title = heavy.Title });
                }
            }

            _page.Tabs = titles.ToArray();
            _selectedId = _ids.Contains(_selectedId) ? _selectedId : WeaponIds.Pistol;
        }

        private void FillPanel(WeaponPanelData panel)
        {
            var data = _defs.Catalog.Find(_selectedId);
            var scrap = _ledgers.Wallet.Balance(Currency.Scrap);
            var isHeld = _selectedId == WeaponIds.Pistol || _selectedId == _ledgers.Loadout.HeavyId;
            var price = data != null ? data.ScrapPrice : 0;
            var cost = isHeld ? _ledgers.Shop.RefillCost(_selectedId) : price;
            panel.IsActionVisible = isHeld || data != null;
            panel.IsActionEnabled = panel.IsActionVisible && cost > 0 && scrap >= cost;
            panel.ActionLabel = (isHeld ? "REFILL " : "BUY ") + cost;
            panel.Category = WeaponCategoryLabel.Format(data != null ? data.Category : _defs.Catalog.PistolCategory);
            panel.Info = WeaponInfo.Describe(_defs, _ledgers, _selectedId);
        }
    }
}
