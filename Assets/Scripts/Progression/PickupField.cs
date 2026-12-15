using System;
using ALS.Core;
using UnityEngine;

namespace ALS.Progression
{
    public class PickupField : MonoBehaviour
    {
        [SerializeField]
        private PickupData _data;

        private OrbLedger _ledger;
        private GameObject[] _pickups;
        private Wallet _wallet;
        private StatModifiers _stats;
        private Transform _player;
        private ISpawner _spawner;

        public event Action<Currency, Vector3> Collected;

        public void Bind(Wallet wallet, StatModifiers stats, Transform player, ISpawner spawner)
        {
            _wallet = wallet;
            _stats = stats;
            _player = player;
            _spawner = spawner;
            _ledger = new OrbLedger(_data.Cap);
            _pickups = new GameObject[_data.Cap];
        }

        public void Drop(Vector3 position, int amount)
        {
            var slot = _ledger.Add(amount);
            if (_pickups[slot] == null)
            {
                _pickups[slot] = _spawner.Spawn(_data.Prefab);
            }

            _pickups[slot].transform.position = new Vector3(position.x, _data.Height, position.z);
            _pickups[slot].SetActive(true);
        }

        private void Update()
        {
            if (_player == null)
            {
                return;
            }

            var radius = _data.PullRadius * (1f + _stats.PickupRadiusBonus);
            var target = _player.position;
            target.y = _data.Height;
            for (var slot = 0; slot < _ledger.Capacity; slot++)
            {
                if (_ledger.IsActive(slot))
                {
                    Pull(slot, target, radius);
                }
            }
        }

        private void Pull(int slot, Vector3 target, float radius)
        {
            var pickup = _pickups[slot].transform;
            var distance = Vector3.Distance(pickup.position, target);
            var state = PickupMagnet.Classify(distance, _data.ContactDistance, radius);
            if (state == MagnetState.Touching)
            {
                _pickups[slot].SetActive(false);
                Collected?.Invoke(_data.Currency, pickup.position);
                _wallet.Add(_data.Currency, PickupRules.Gain(_ledger.Remove(slot), _data.Currency, _stats));
            }
            else if (state == MagnetState.Pulling)
            {
                pickup.position = Vector3.MoveTowards(pickup.position, target, _data.PullSpeed * Time.deltaTime);
            }
        }
    }
}
