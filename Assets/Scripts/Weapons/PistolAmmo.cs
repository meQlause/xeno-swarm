using System;
using ALS.Core;

namespace ALS.Weapons
{
    public class PistolAmmo
    {
        private readonly StoryInventory _inventory;

        public PistolAmmo(StoryInventory inventory)
        {
            _inventory = inventory;
        }

        public event Action Changed;

        public int MagazineSize { get; private set; }

        public int MaxReserve { get; private set; }

        public int Magazine => _inventory.PistolMagazine;

        public int Reserve => _inventory.PistolReserve;

        public bool IsConfigured => MagazineSize > 0;

        public bool IsEmpty => IsConfigured && Magazine <= 0 && Reserve <= 0;

        public bool NeedsReload => IsConfigured && Magazine < MagazineSize && Reserve > 0;

        public int MissingRounds =>
            IsConfigured ? Math.Max(0, MagazineSize - Magazine) + Math.Max(0, MaxReserve - Reserve) : 0;

        public void SetCapacity(int magazineSize, int maxReserve)
        {
            var changed = magazineSize != MagazineSize || maxReserve != MaxReserve;
            MagazineSize = magazineSize;
            MaxReserve = maxReserve;
            if (magazineSize > 0 && _inventory.PistolMagazine < 0)
            {
                _inventory.PistolMagazine = magazineSize;
                changed = true;
            }

            if (magazineSize > 0 && _inventory.PistolReserve < 0)
            {
                _inventory.PistolReserve = maxReserve;
                changed = true;
            }

            if (changed)
            {
                Changed?.Invoke();
            }
        }

        public bool TryConsume(int rounds)
        {
            if (!IsConfigured || rounds <= 0 || Magazine < rounds)
            {
                return false;
            }

            _inventory.PistolMagazine -= rounds;
            Changed?.Invoke();
            return true;
        }

        public void Reload()
        {
            if (NeedsReload)
            {
                Load();
                Changed?.Invoke();
            }
        }

        public bool Refill()
        {
            if (MissingRounds <= 0)
            {
                return false;
            }

            _inventory.PistolMagazine = MagazineSize;
            _inventory.PistolReserve = MaxReserve;
            Changed?.Invoke();
            return true;
        }

        public void Secure(float share)
        {
            var target = (int)Math.Ceiling((MagazineSize + MaxReserve) * share);
            var missing = target - Magazine - Reserve;
            if (IsConfigured && missing > 0)
            {
                _inventory.PistolReserve += missing;
                Load();
                Changed?.Invoke();
            }
        }

        public bool AddShare(float share)
        {
            if (!IsConfigured || Reserve >= MaxReserve || share <= 0f)
            {
                return false;
            }

            var added = (int)Math.Ceiling(Math.Round(MaxReserve * share, 4));
            _inventory.PistolReserve = Math.Min(MaxReserve, Reserve + added);
            Changed?.Invoke();
            return true;
        }

        private void Load()
        {
            var moved = Math.Max(0, Math.Min(MagazineSize - Magazine, Reserve));
            _inventory.PistolMagazine += moved;
            _inventory.PistolReserve -= moved;
        }
    }
}
