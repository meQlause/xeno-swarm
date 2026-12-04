using ALS.Combat;
using UnityEngine;

namespace ALS.Weapons
{
    public class FlameBurn
    {
        private readonly HeavyWeaponData _data;
        private readonly WeaponServices _services;
        private readonly BurnLedger<Collider> _ledger;

        public FlameBurn(HeavyWeaponData data, WeaponServices services)
        {
            _data = data;
            _services = services;
            _ledger = new BurnLedger<Collider>(data.BurnCapacity, data.BurnTickSeconds);
        }

        public void Ignite(Collider target)
        {
            _ledger.Ignite(target, _data.BurnSeconds);
        }

        public void Tick(float deltaTime)
        {
            _ledger.Tick(deltaTime, Burn);
        }

        private bool Burn(Collider target)
        {
            if (target == null || !target.gameObject.activeInHierarchy)
            {
                return false;
            }

            if (target.TryGetComponent<IDamageable>(out var victim))
            {
                var stats = new HitStats(_data.BurnDamagePerTick, _services.Stats.DamageBonus, 0f, 1f);
                victim.ReceiveDamage(_services.Rules.Roll(stats, target.transform.position, Vector3.zero));
            }

            return true;
        }
    }
}
