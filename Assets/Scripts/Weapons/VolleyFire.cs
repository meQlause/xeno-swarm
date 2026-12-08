using UnityEngine;

namespace ALS.Weapons
{
    public class VolleyFire : IHeavyFire
    {
        private readonly HeavyWeaponData _data;
        private readonly BoltPool _bolts;
        private readonly WeaponServices _services;

        public VolleyFire(HeavyWeaponData data, BoltPool bolts, WeaponServices services)
        {
            _data = data;
            _bolts = bolts;
            _services = services;
        }

        public void Fire(Vector3 origin, Vector3 aim, Transform shooter)
        {
            var mod = _data.Signature.Mod;
            var activeMod =
                mod != SignatureMod.None && _services.Stats.HasSignature((int)mod) ? mod : SignatureMod.None;
            for (var index = 0; index < _data.Pellets; index++)
            {
                var fanned = SpreadRules.Fan(aim, index, _data.Pellets, _data.PelletFanDegrees);
                var direction = SpreadRules.Apply(fanned, _data.Bolt.SpreadDegrees, _services.Random);
                _bolts.Launch(origin, direction, shooter, activeMod);
            }
        }
    }
}
