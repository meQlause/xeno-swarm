using System;
using ALS.Core;
using ALS.UI;
using ALS.Weapons;
using UnityEngine;

namespace ALS.Game
{
    public class WaveWeaponChoice
    {
        private const int LevelInterval = 3;
        private const int TierTwoWave = 4;
        private const int TierThreeWave = 7;

        private readonly WaveWeaponPool _pool;
        private readonly WeaponLoadout _loadout;
        private readonly Func<int> _currentWave;
        private readonly Sprite _icon;

        public WaveWeaponChoice(WaveWeaponPool pool, WeaponLoadout loadout, Func<int> currentWave, Sprite icon)
        {
            _pool = pool;
            _loadout = loadout;
            _currentWave = currentWave;
            _icon = icon;
        }

        public event Action<HeavyWeaponData> WeaponEquipped;

        public static bool ShouldOffer(int level) => level > 0 && level % LevelInterval == 0;

        public static void EquipWeapon(WeaponLoadout loadout, HeavyWeaponData weapon)
        {
            if (loadout == null || weapon == null)
            {
                return;
            }

            loadout.SetCapacity(weapon.MagazineSize, weapon.MaxReserve);
            if (loadout.HeavyId == weapon.WeaponId)
            {
                loadout.Refill();
                if (!loadout.IsHeavyActive)
                {
                    loadout.Toggle();
                }

                return;
            }

            loadout.Equip(new HeavyStack(weapon.WeaponId, weapon.MagazineSize, weapon.MaxReserve));
        }

        public static Rarity RarityForWave(int wave)
        {
            if (wave >= TierThreeWave)
            {
                return Rarity.Legendary;
            }

            return wave >= TierTwoWave ? Rarity.Epic : Rarity.Rare;
        }

        public bool TryBuildOffer(int level, out CardData card, out HeavyWeaponData weapon)
        {
            if (!ShouldOffer(level))
            {
                card = default;
                weapon = null;
                return false;
            }

            var wave = Math.Max(1, _currentWave != null ? _currentWave() : 1);
            weapon = _pool.Pick(wave, _loadout.HeavyId);
            if (weapon == null)
            {
                card = default;
                return false;
            }

            card = BuildCard(weapon, RarityForWave(wave));
            return true;
        }

        public CardData BuildCard(HeavyWeaponData weapon, Rarity rarity)
        {
            var title = "EQUIP " + weapon.Title.ToUpperInvariant();
            var category = WeaponCategoryLabel.Format(weapon.Category);
            var description = category + " | " + weapon.MagazineSize + "/" + weapon.MaxReserve + " AMMO";
            return new CardData(title, description, _icon, rarity);
        }

        public void ApplyOffer(HeavyWeaponData weapon)
        {
            EquipWeapon(_loadout, weapon);
            if (weapon != null)
            {
                WeaponEquipped?.Invoke(weapon);
            }
        }
    }
}
