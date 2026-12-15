using System;
using ALS.Core;
using UnityEngine;

namespace ALS.Progression
{
    public class AmmoPickup : MonoBehaviour
    {
        [SerializeField]
        private string _id;

        [SerializeField]
        private AmmoPickupData _data;

        private IAmmoReceiver _receiver;
        private Transform _player;

        public event Action<AmmoPickup> Collected;

        public string PickupId => _id ?? string.Empty;

        public void Bind(IAmmoReceiver receiver, Transform player)
        {
            _receiver = receiver;
            _player = player;
        }

        private void Update()
        {
            if (_player == null)
            {
                return;
            }

            var target = _player.position;
            target.y = transform.position.y;
            var distance = Vector3.Distance(transform.position, target);
            var state = PickupMagnet.Classify(distance, _data.ContactDistance, _data.PullRadius);
            if (state == MagnetState.Touching && _receiver.AddAmmoShare(_data.AmmoShare))
            {
                gameObject.SetActive(false);
                Collected?.Invoke(this);
            }
            else if (state == MagnetState.Pulling)
            {
                var step = _data.PullSpeed * Time.deltaTime;
                transform.position = Vector3.MoveTowards(transform.position, target, step);
            }
        }
    }
}
