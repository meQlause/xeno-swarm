using System;
using ALS.Core;
using UnityEngine;

namespace ALS.Progression
{
    public class PlacedPickup : MonoBehaviour
    {
        [SerializeField]
        private string _id;

        [SerializeField]
        private PickupData _data;

        [SerializeField]
        [Min(1)]
        private int _amount = 5;

        private Wallet _wallet;
        private StatModifiers _stats;
        private Transform _player;

        public event Action<PlacedPickup> Collected;

        public string PickupId => _id;

        public Currency Currency => _data.Currency;

        public void Bind(Wallet wallet, StatModifiers stats, Transform player)
        {
            _wallet = wallet;
            _stats = stats;
            _player = player;
        }

        private void Update()
        {
            var target = _player.position;
            target.y = transform.position.y;
            var distance = Vector3.Distance(transform.position, target);
            var radius = _data.PullRadius * (1f + _stats.PickupRadiusBonus);
            var state = PickupMagnet.Classify(distance, _data.ContactDistance, radius);
            if (state == MagnetState.Touching)
            {
                Collect();
            }
            else if (state == MagnetState.Pulling)
            {
                var step = _data.PullSpeed * Time.deltaTime;
                transform.position = Vector3.MoveTowards(transform.position, target, step);
            }
        }

        private void Collect()
        {
            gameObject.SetActive(false);
            _wallet.Add(_data.Currency, PickupRules.Gain(_amount, _data.Currency, _stats));
            Collected?.Invoke(this);
        }
    }
}
