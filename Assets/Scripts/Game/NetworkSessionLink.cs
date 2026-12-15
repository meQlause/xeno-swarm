using ALS.Combat;
using ALS.Net;
using ALS.Player;
using UnityEngine;

namespace ALS.Game
{
    [DefaultExecutionOrder(LinkOrder)]
    public class NetworkSessionLink : MonoBehaviour
    {
        private const int LinkOrder = 100;

        [SerializeField]
        private GameBootstrap _bootstrap;

        [SerializeField]
        private NetSessionHost _session;

        [SerializeField]
        private PlayerController _scenePlayer;

        [SerializeField]
        private HealthComponent _sceneHealth;

        private void Start()
        {
            if (_session.Mode == NetMode.Offline)
            {
                return;
            }

            if (_session.Mode == NetMode.Server)
            {
                _bootstrap.Targets.Remove(_scenePlayer.transform);
                _scenePlayer.gameObject.SetActive(false);
            }

            _session.Roster.Added += OnAvatarAdded;
            _session.Roster.Removed += OnAvatarRemoved;
        }

        private void OnAvatarAdded(NetPlayerAvatar avatar)
        {
            if (!avatar.IsOwner)
            {
                _bootstrap.Targets.Add(avatar.transform);
                avatar.Health.Health.Died += () => _bootstrap.Targets.Remove(avatar.transform);
                return;
            }

            avatar.Follow(_scenePlayer.transform);
            _scenePlayer.Teleport(avatar.SpawnPoint);
            _sceneHealth.ResetHealth(avatar.MaxHealth);
            avatar.Health.Health.Changed += MirrorHealth;
        }

        private void OnAvatarRemoved(NetPlayerAvatar avatar)
        {
            _bootstrap.Targets.Remove(avatar.transform);
        }

        private void MirrorHealth(int current, int maximum)
        {
            _sceneHealth.Health.Mirror(current);
        }
    }
}
