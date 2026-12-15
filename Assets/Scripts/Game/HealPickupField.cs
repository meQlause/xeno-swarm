using ALS.Combat;
using ALS.Core;
using ALS.Progression;
using UnityEngine;

namespace ALS.Game
{
    public class HealPickupField : MonoBehaviour
    {
        [SerializeField]
        private HealPickupData _data;

        private OrbLedger _ledger;
        private GameObject[] _pickups;
        private Health _health;
        private Transform _player;
        private ISpawner _spawner;

        public void Bind(Health health, Transform player, ISpawner spawner)
        {
            _health = health;
            _player = player;
            _spawner = spawner;
            _ledger = new OrbLedger(_data.Cap);
            _pickups = new GameObject[_data.Cap];
        }

        public void Drop(Vector3 position)
        {
            var slot = _ledger.Add(1);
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

            var target = _player.position;
            target.y = _data.Height;
            for (var slot = 0; slot < _ledger.Capacity; slot++)
            {
                if (_ledger.IsActive(slot))
                {
                    Pull(slot, target);
                }
            }
        }

        private void Pull(int slot, Vector3 target)
        {
            var pickup = _pickups[slot].transform;
            var distance = Vector3.Distance(pickup.position, target);
            var state = PickupMagnet.Classify(distance, _data.ContactDistance, _data.PullRadius);
            if (state == MagnetState.Touching && _health.Current < _health.Max)
            {
                _ledger.Remove(slot);
                _pickups[slot].SetActive(false);
                _health.Heal(HealRules.Amount(_health.Max, _data.HealFraction));
            }
            else if (state == MagnetState.Pulling)
            {
                pickup.position = Vector3.MoveTowards(pickup.position, target, _data.PullSpeed * Time.deltaTime);
            }
        }
    }
}
