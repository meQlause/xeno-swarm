using System;
using UnityEngine;

namespace ALS.Game
{
    public class Workbench : MonoBehaviour
    {
        [SerializeField]
        private Checkpoint _checkpoint;

        private Transform _player;
        private bool _isInside;

        public event Action<bool> PresenceChanged;

        public bool IsInside => _isInside;

        public void Bind(Transform player)
        {
            _player = player;
        }

        private void Update()
        {
            if (_player == null)
            {
                return;
            }

            var isInside = _checkpoint.Contains(_player.position);
            if (isInside != _isInside)
            {
                _isInside = isInside;
                PresenceChanged?.Invoke(isInside);
            }
        }
    }
}
