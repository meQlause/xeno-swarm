using System;
using ALS.Combat;
using ALS.Core;
using UnityEngine;

namespace ALS.Weapons
{
    public class FlameBurn : IHeavyTicker
    {
        private const int MaxPatches = 12;

        private readonly HeavyWeaponData _data;
        private readonly WeaponServices _services;
        private readonly BurnLedger<Collider> _ledger;
        private readonly Func<Collider, bool> _burn;
        private readonly Vector3[] _patchCenters = new Vector3[MaxPatches];
        private readonly float[] _patchRemaining = new float[MaxPatches];
        private readonly float[] _patchTick = new float[MaxPatches];
        private readonly Collider[] _patchHits;
        private int _patchCount;
        private LayerMask _patchMask;

        public FlameBurn(HeavyWeaponData data, WeaponServices services)
        {
            _data = data;
            _services = services;
            _ledger = new BurnLedger<Collider>(data.BurnCapacity, data.BurnTickSeconds);
            _patchHits = new Collider[data.Bolt.BlastCapacity];
            _burn = Burn;
        }

        public void Ignite(Collider target)
        {
            _ledger.Ignite(target, _data.BurnSeconds);
        }

        public void AddPatch(Vector3 center, LayerMask enemyMask)
        {
            _patchMask = enemyMask;
            var slot = _patchCount < MaxPatches ? _patchCount++ : 0;
            _patchCenters[slot] = center;
            _patchRemaining[slot] = SignatureRules.LingeringDurationFor(true);
            _patchTick[slot] = SignatureRules.LingeringFireTickSeconds;
        }

        public void Tick(float deltaTime)
        {
            _ledger.Tick(deltaTime, _burn);
            TickPatches(deltaTime);
        }

        private void TickPatches(float deltaTime)
        {
            for (var index = _patchCount - 1; index >= 0; index--)
            {
                _patchRemaining[index] -= deltaTime;
                _patchTick[index] -= deltaTime;
                if (_patchRemaining[index] <= 0f)
                {
                    RemovePatch(index);
                    continue;
                }

                if (_patchTick[index] <= 0f)
                {
                    _patchTick[index] += SignatureRules.LingeringFireTickSeconds;
                    ScorchPatch(_patchCenters[index]);
                }
            }
        }

        private void ScorchPatch(Vector3 center)
        {
            var count = Physics.OverlapSphereNonAlloc(
                center,
                SignatureRules.LingeringFireRadius,
                _patchHits,
                _patchMask
            );
            for (var index = 0; index < count; index++)
            {
                BurnCollider(_patchHits[index]);
            }
        }

        private void RemovePatch(int index)
        {
            _patchCount--;
            _patchCenters[index] = _patchCenters[_patchCount];
            _patchRemaining[index] = _patchRemaining[_patchCount];
            _patchTick[index] = _patchTick[_patchCount];
        }

        private bool Burn(Collider target)
        {
            if (target == null || !target.gameObject.activeInHierarchy)
            {
                return false;
            }

            BurnCollider(target);
            return true;
        }

        private void BurnCollider(Collider target)
        {
            if (target == null || !target.gameObject.activeInHierarchy)
            {
                return;
            }

            if (target.TryGetComponent<IDamageable>(out var victim))
            {
                var stats = new HitStats(_data.BurnDamagePerTick, _services.Stats.DamageBonus, 0f, 1f);
                var info = _services
                    .Rules.Roll(stats, target.transform.position, Vector3.zero)
                    .WithKind(DamageKind.Fire);
                victim.ReceiveDamage(info);
            }

            if (target.TryGetComponent<IStatusTarget>(out var statusTarget))
            {
                statusTarget.ApplyElement(DamageKind.Fire, 1f);
            }
        }
    }
}
