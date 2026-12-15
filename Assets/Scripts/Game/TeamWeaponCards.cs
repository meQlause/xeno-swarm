using System;
using System.Collections.Generic;
using ALS.Core;
using ALS.Weapons;

namespace ALS.Game
{
    public class TeamWeaponCards
    {
        private readonly Queue<int> _levels = new Queue<int>();
        private readonly WaveWeaponPool _pool;
        private readonly WeaponCatalog _catalog;
        private readonly Func<int> _currentWave;
        private int _openLevel;

        public TeamWeaponCards(WaveWeaponPool pool, WeaponCatalog catalog, Func<int> currentWave)
        {
            _pool = pool;
            _catalog = catalog;
            _currentWave = currentWave;
        }

        public void Enqueue(int level) => _levels.Enqueue(level);

        public void Reset()
        {
            _levels.Clear();
            _openLevel = 0;
        }

        public void Requeue()
        {
            if (_openLevel > 0)
            {
                _levels.Enqueue(_openLevel);
                _openLevel = 0;
            }
        }

        public WeaponOffer Open()
        {
            _openLevel = _levels.Count > 0 ? _levels.Dequeue() : 0;
            if (!WaveWeaponChoice.ShouldOffer(_openLevel))
            {
                return WeaponOffer.None;
            }

            var wave = Math.Max(1, _currentWave());
            var weapon = _pool.Pick(wave, string.Empty);
            if (weapon == null)
            {
                return WeaponOffer.None;
            }

            return new WeaponOffer(_catalog.IndexOf(weapon.WeaponId), (int)WaveWeaponChoice.RarityForWave(wave));
        }
    }
}
