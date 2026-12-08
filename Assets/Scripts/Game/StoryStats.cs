using ALS.Combat;
using ALS.Core;
using ALS.Progression;
using UnityEngine;

namespace ALS.Game
{
    public class StoryStats
    {
        private readonly StoryDefinitions _defs;
        private readonly StoryLedgers _ledgers;
        private readonly StatModifiers _stats;
        private readonly Health _health;
        private readonly int _baseMaxHealth;

        public StoryStats(StoryDefinitions defs, StoryLedgers ledgers, StatModifiers stats, Health health)
        {
            _defs = defs;
            _ledgers = ledgers;
            _stats = stats;
            _health = health;
            _baseMaxHealth = health.Max;
        }

        public void Apply()
        {
            _stats.Reset();
            foreach (var node in _defs.Tree.Nodes)
            {
                if (_ledgers.Skills.IsOwned(node.NodeId))
                {
                    ApplyNode(node.Effects);
                }
            }

            ApplyTracks();
            ApplySignatures();
            ApplyHealth();
            ApplyAmmo();
        }

        private void ApplySignatures()
        {
            if (WeaponInfo.IsSignatureUnlocked(_defs, _ledgers, WeaponIds.Pistol))
            {
                _stats.UnlockSignature((int)_defs.Catalog.PistolSignature.Mod);
            }

            foreach (var heavy in _defs.Catalog.Heavies)
            {
                if (WeaponInfo.IsSignatureUnlocked(_defs, _ledgers, heavy.WeaponId))
                {
                    _stats.UnlockSignature((int)heavy.Signature.Mod);
                }
            }
        }

        private void ApplyTracks()
        {
            var loadout = _ledgers.Loadout;
            foreach (var track in _defs.Tracks)
            {
                if (!TrackScope.Applies(track.WeaponId, track.Effect, loadout.ActiveWeaponId, loadout.HeavyId))
                {
                    continue;
                }

                var tier = _ledgers.Upgrades.Tier(track.TrackId);
                for (var index = 0; index < tier; index++)
                {
                    _stats.Apply(track.Effect, track.AmountAt(index));
                }
            }
        }

        private void ApplyAmmo()
        {
            var catalog = _defs.Catalog;
            _ledgers.Loadout.SetPistolCapacity(catalog.PistolMagazineSize, catalog.PistolMaxReserve);
            var data = catalog.Find(_ledgers.Loadout.HeavyId);
            if (data != null)
            {
                var reserve = Mathf.RoundToInt(data.MaxReserve * (1f + _stats.AmmoCapacityBonus));
                _ledgers.Loadout.SetCapacity(data.MagazineSize, reserve);
            }
        }

        private void ApplyNode(SkillEffectEntry[] effects)
        {
            foreach (var entry in effects)
            {
                _stats.Apply(entry.Effect, entry.Amount);
            }
        }

        private void ApplyHealth()
        {
            var flat = _baseMaxHealth + _stats.MaxHealthBonus;
            _health.SetMax(Mathf.RoundToInt(flat * (1f + _stats.MaxHealthPercent)), true);
            _health.SetArmor(_stats.Armor);
        }
    }
}
