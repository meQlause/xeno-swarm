using ALS.Core;
using ALS.Map;
using ALS.Player;
using UnityEngine;

namespace ALS.Game
{
    public class BouncePad : MonoBehaviour
    {
        private readonly Cooldown _flight = new Cooldown();

        [SerializeField]
        private HazardData _data;

        [SerializeField]
        private Transform _target;

        private PlayerController _player;
        private bool _isFlying;

        public void Bind(PlayerController player)
        {
            _player = player;
        }

        private void Update()
        {
            if (_player == null)
            {
                return;
            }

            if (_isFlying)
            {
                Fly();
            }
            else if (PropRules.IsWithin(transform.position, _player.transform.position, _data.Radius))
            {
                Launch();
            }
        }

        private void Launch()
        {
            var velocity = HazardRules.LaunchVelocity(transform.position, _target.position, _data.Seconds);
            _player.Leap(velocity);
            _flight.Start(_data.Seconds);
            _isFlying = true;
        }

        private void Fly()
        {
            _flight.Tick(Time.deltaTime);
            if (_flight.IsReady)
            {
                _player.Land();
                _isFlying = false;
            }
        }
    }
}
