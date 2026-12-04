using System;
using UnityEngine;

namespace ALS.Game
{
    public class Checkpoint : MonoBehaviour
    {
        [SerializeField]
        private string _id;

        [SerializeField]
        private Transform _respawnPoint;

        [SerializeField]
        [Min(0.5f)]
        private float _radius = 3f;

        private bool _isInside;

        public event Action<Checkpoint> Reached;

        public string CheckpointId => _id;

        public Vector3 RespawnPosition => _respawnPoint.position;

        public bool Contains(Vector3 position)
        {
            var offset = position - transform.position;
            return (offset.x * offset.x) + (offset.z * offset.z) <= _radius * _radius;
        }

        public void Tick(Vector3 playerPosition)
        {
            var isInside = Contains(playerPosition);
            if (isInside && !_isInside)
            {
                Reached?.Invoke(this);
            }

            _isInside = isInside;
        }
    }
}
