using System;
using System.Collections.Generic;
using ALS.Core;
using ALS.Weapons;

namespace ALS.Game
{
    public class WaveWeaponPool
    {
        private const int TierTwoWave = 4;
        private const int TierThreeWave = 7;

        private static readonly string[] _tierOne = { "rifle", "shotgun", "flamer", "cryo" };
        private static readonly string[] _tierTwo = { "railgun", "minigun", "arcgun", "sawlauncher" };
        private static readonly string[] _tierThree = { "launcher", "minelayer", "drone", "blackhole" };

        private readonly WeaponCatalog _catalog;
        private readonly IRandomSource _random;
        private readonly List<HeavyWeaponData> _eligible = new List<HeavyWeaponData>();
        private readonly List<HeavyWeaponData> _alternatives = new List<HeavyWeaponData>();

        public WaveWeaponPool(WeaponCatalog catalog, IRandomSource random)
        {
            _catalog = catalog;
            _random = random;
        }

        public static bool IsUnlockedAtWave(string weaponId, int wave)
        {
            if (string.IsNullOrEmpty(weaponId))
            {
                return false;
            }

            if (Contains(_tierOne, weaponId))
            {
                return true;
            }

            if (wave >= TierTwoWave && Contains(_tierTwo, weaponId))
            {
                return true;
            }

            return wave >= TierThreeWave && Contains(_tierThree, weaponId);
        }

        public HeavyWeaponData Pick(int wave, string currentHeavyId)
        {
            if (_catalog == null || _catalog.Heavies == null)
            {
                return null;
            }

            CollectCandidates(wave, currentHeavyId);
            var pool = _alternatives.Count > 0 ? _alternatives : _eligible;
            if (pool.Count == 0)
            {
                return null;
            }

            var index = Math.Min((int)(_random.NextValue() * pool.Count), pool.Count - 1);
            return pool[Math.Max(0, index)];
        }

        private static bool Contains(string[] ids, string weaponId)
        {
            for (var index = 0; index < ids.Length; index++)
            {
                if (ids[index] == weaponId)
                {
                    return true;
                }
            }

            return false;
        }

        private void CollectCandidates(int wave, string currentHeavyId)
        {
            _eligible.Clear();
            _alternatives.Clear();
            foreach (var weapon in _catalog.Heavies)
            {
                if (weapon == null || !IsUnlockedAtWave(weapon.WeaponId, wave))
                {
                    continue;
                }

                _eligible.Add(weapon);
                if (weapon.WeaponId != currentHeavyId)
                {
                    _alternatives.Add(weapon);
                }
            }
        }
    }
}
