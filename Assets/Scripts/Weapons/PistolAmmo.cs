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

        public int MagazineSize { get; private set; }

        public int MaxReserve { get; private set; }

        public int Magazine => _inventory.PistolMagazine;

        public int Reserve => _inventory.PistolReserve;

        public bool IsConfigured => MagazineSize > 0;

        public bool IsEmpty => IsConfigured && Magazine <= 0 && Reserve <= 0;

        public bool NeedsReload => IsConfigured && Magazine < MagazineSize && Reserve > 0;

        public int MissingRounds =>
            IsConfigured ? Math.Max(0, MagazineSize - Magazine) + Math.Max(0, MaxReserve - Reserve) : 0;

        public bool SetCapacity(int magazineSize, int maxReserve)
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

            return changed;
        }

        public bool TryConsume(int rounds)
        {
            if (!IsConfigured || rounds <= 0 || Magazine < rounds)
            {
                return false;
            }

            _inventory.PistolMagazine -= rounds;
            return true;
        }

        public bool Reload()
        {
            if (!IsConfigured)
            {
                return false;
            }

            var moved = Math.Min(MagazineSize - Magazine, Reserve);
            if (moved <= 0)
            {
                return false;
            }

            _inventory.PistolMagazine += moved;
            _inventory.PistolReserve -= moved;
            return true;
        }

        public bool Refill()
        {
            if (MissingRounds <= 0)
            {
                return false;
            }

            _inventory.PistolMagazine = MagazineSize;
            _inventory.PistolReserve = MaxReserve;
            return true;
        }

        public bool Secure(float share)
        {
            var target = (int)Math.Ceiling((MagazineSize + MaxReserve) * share);
            var missing = target - Magazine - Reserve;
            if (!IsConfigured || missing <= 0)
            {
                return false;
            }

            _inventory.PistolReserve += missing;
            Reload();
            return true;
        }

        public bool AddShare(float share)
        {
            if (!IsConfigured || Reserve >= MaxReserve || share <= 0f)
            {
                return false;
            }

            var added = (int)Math.Ceiling(Math.Round(MaxReserve * share, 4));
            _inventory.PistolReserve = Math.Min(MaxReserve, Reserve + added);
            return true;
        }
    }
}
