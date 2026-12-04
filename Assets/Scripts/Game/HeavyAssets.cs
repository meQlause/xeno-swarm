using ALS.Progression;
using ALS.Weapons;

namespace ALS.Game
{
    public readonly struct HeavyAssets
    {
        public HeavyAssets(HeavyMount mount, HeavyPickup drop, AmmoPickup ammo, HeavyFeel feel)
        {
            Mount = mount;
            Drop = drop;
            Ammo = ammo;
            Feel = feel;
        }

        public HeavyMount Mount { get; }

        public HeavyPickup Drop { get; }

        public AmmoPickup Ammo { get; }

        public HeavyFeel Feel { get; }
    }
}
