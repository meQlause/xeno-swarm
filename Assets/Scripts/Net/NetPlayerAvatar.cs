using ALS.Combat;
using ALS.Player;
using Unity.Netcode;
using UnityEngine;

namespace ALS.Net
{
    public class NetPlayerAvatar : NetworkBehaviour
    {
        private readonly NetworkVariable<Vector3> _spawnPoint = new NetworkVariable<Vector3>();

        [SerializeField]
        private NetAvatarData _avatar;

        [SerializeField]
        private PlayerData _player;

        [SerializeField]
        private HealthComponent _health;

        [SerializeField]
        private NetAvatarPuppet _puppet;

        [SerializeField]
        private Animator _animator;

        private NetAvatarRoster _roster;
        private Transform _followed;

        public HealthComponent Health => _health;

        public Vector3 SpawnPoint => _spawnPoint.Value;

        public int MaxHealth => _player.MaxHealth;

        public void Follow(Transform body) => _followed = body;

        public override void OnNetworkSpawn()
        {
            _health.IsProtectedFromPlayers = true;
            if (IsServer)
            {
                _spawnPoint.Value = _avatar.PointFor(OwnerClientId);
                _health.ResetHealth(_player.MaxHealth);
            }

            var isShown = !IsServer && !IsOwner;
            ShowVisuals(isShown);
            _puppet.enabled = isShown;
            _roster = NetworkManager.GetComponent<NetAvatarRoster>();
            _roster.Add(this);
        }

        public override void OnNetworkDespawn()
        {
            _roster.Remove(this);
        }

        private void LateUpdate()
        {
            if (_followed != null)
            {
                transform.SetPositionAndRotation(_followed.position, _followed.rotation);
            }
        }

        private void ShowVisuals(bool isShown)
        {
            _animator.enabled = isShown;
            foreach (var render in GetComponentsInChildren<Renderer>(true))
            {
                render.enabled = isShown;
            }

            foreach (var lamp in GetComponentsInChildren<Light>(true))
            {
                lamp.enabled = isShown;
            }
        }
    }
}
