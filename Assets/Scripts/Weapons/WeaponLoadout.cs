using System;
using ALS.Core;

namespace ALS.Weapons
{
    public class WeaponLoadout : IAmmoReceiver
    {
        private readonly StoryInventory _inventory;
        private readonly PistolAmmo _pistol;

        public WeaponLoadout(StoryInventory inventory)
        {
            _inventory = inventory;
            _pistol = new PistolAmmo(inventory);
        }

        public event Action ActiveChanged;
        public event Action AmmoChanged;
        public event Action<HeavyStack> Displaced;

        public LoadoutSlot ActiveSlot { get; private set; }
        public int MagazineSize { get; private set; }
        public int MaxReserve { get; private set; }
        public string HeavyId => _inventory.HeavyId;
        public bool HasHeavy => HeavyId.Length > 0;
        public int Magazine => _inventory.HeavyMagazine;
        public int Reserve => _inventory.HeavyReserve;
        public bool IsHeavyActive => ActiveSlot == LoadoutSlot.Heavy;
        public string ActiveWeaponId => IsHeavyActive ? HeavyId : WeaponIds.Pistol;
        public bool IsEmpty => HasHeavy && Magazine == 0 && Reserve == 0;
        public bool NeedsReload => Magazine < MagazineSize && Reserve > 0;
        public PistolAmmo Pistol => _pistol;
        public int ActiveMagazine => IsHeavyActive ? Magazine : _pistol.Magazine;
        public int ActiveReserve => IsHeavyActive ? Reserve : _pistol.Reserve;
        public int ActiveMagazineSize => IsHeavyActive ? MagazineSize : _pistol.MagazineSize;
        public int ActiveMaxReserve => IsHeavyActive ? MaxReserve : _pistol.MaxReserve;
        public int MissingRounds => HasHeavy ? (MagazineSize - Magazine) + (MaxReserve - Reserve) : 0;

        public void SetPistolCapacity(int magazineSize, int maxReserve) =>
            NotifyAmmo(_pistol.SetCapacity(magazineSize, maxReserve));

        public void SetCapacity(int magazineSize, int maxReserve)
        {
            if (magazineSize == MagazineSize && maxReserve == MaxReserve)
            {
                return;
            }

            MagazineSize = magazineSize;
            MaxReserve = maxReserve;
            AmmoChanged?.Invoke();
        }

        public void Equip(HeavyStack incoming)
        {
            _inventory.AddWeapon(incoming.WeaponId);
            if (incoming.WeaponId == HeavyId)
            {
                AddRounds(incoming.Magazine + incoming.Reserve);
                return;
            }

            var displaced = new HeavyStack(HeavyId, Magazine, Reserve);
            _inventory.HeavyId = incoming.WeaponId;
            _inventory.HeavyMagazine = incoming.Magazine;
            _inventory.HeavyReserve = incoming.Reserve;
            ActiveSlot = LoadoutSlot.Heavy;
            ActiveChanged?.Invoke();
            AmmoChanged?.Invoke();
            if (displaced.HasWeapon)
            {
                Displaced?.Invoke(displaced);
            }
        }

        public void Clear()
        {
            _inventory.ClearHeavy();
            ActiveSlot = LoadoutSlot.Pistol;
            ActiveChanged?.Invoke();
            AmmoChanged?.Invoke();
        }

        public bool Toggle()
        {
            var target = IsHeavyActive ? LoadoutSlot.Pistol : LoadoutSlot.Heavy;
            if (target == LoadoutSlot.Heavy && (!HasHeavy || IsEmpty))
            {
                return false;
            }

            ActiveSlot = target;
            ActiveChanged?.Invoke();
            return true;
        }

        public bool TryConsume(int rounds)
        {
            if (!HasHeavy || Magazine < rounds)
            {
                return false;
            }

            _inventory.HeavyMagazine -= rounds;
            AmmoChanged?.Invoke();
            if (IsEmpty && IsHeavyActive)
            {
                ActiveSlot = LoadoutSlot.Pistol;
                ActiveChanged?.Invoke();
            }

            return true;
        }

        public void Reload()
        {
            var moved = Math.Min(MagazineSize - Magazine, Reserve);
            if (moved > 0)
            {
                _inventory.HeavyMagazine += moved;
                _inventory.HeavyReserve -= moved;
                AmmoChanged?.Invoke();
            }
        }

        public bool Refill()
        {
            if (MissingRounds <= 0)
            {
                return false;
            }

            _inventory.HeavyMagazine = MagazineSize;
            _inventory.HeavyReserve = MaxReserve;
            AmmoChanged?.Invoke();
            return true;
        }

        public bool TryConsumePistol(int rounds)
        {
            if (!_pistol.TryConsume(rounds))
            {
                return false;
            }

            AmmoChanged?.Invoke();
            if (_pistol.IsEmpty && !IsHeavyActive && HasHeavy && !IsEmpty)
            {
                ActiveSlot = LoadoutSlot.Heavy;
                ActiveChanged?.Invoke();
            }

            return true;
        }

        public void ReloadPistol() => NotifyAmmo(_pistol.Reload());

        public bool RefillPistol() => NotifyAmmo(_pistol.Refill());
        public void SecurePistol(float share) => NotifyAmmo(_pistol.Secure(share));

        public bool AddAmmoShare(float share)
        {
            if (share <= 0f)
            {
                return false;
            }

            return IsHeavyActive
                ? AddHeavyShare(share) || NotifyAmmo(_pistol.AddShare(share))
                : NotifyAmmo(_pistol.AddShare(share)) || AddHeavyShare(share);
        }

        private bool AddHeavyShare(float share)
        {
            if (!HasHeavy || Reserve >= MaxReserve)
            {
                return false;
            }

            AddRounds((int)Math.Ceiling(MaxReserve * share));
            return true;
        }

        private bool NotifyAmmo(bool changed)
        {
            if (changed)
            {
                AmmoChanged?.Invoke();
            }

            return changed;
        }

        private void AddRounds(int rounds)
        {
            _inventory.HeavyReserve = Math.Max(Reserve, Math.Min(MaxReserve, Reserve + rounds));
            AmmoChanged?.Invoke();
        }
    }
}
