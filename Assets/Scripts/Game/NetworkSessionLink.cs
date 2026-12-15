using ALS.Combat;
using ALS.Enemies;
using ALS.Net;
using ALS.Player;
using ALS.UI;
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

        [SerializeField]
        private BurrowSpawner _burrows;

        [SerializeField]
        private BossSpawner _bosses;

        [SerializeField]
        private GhostField _ghosts;

        [SerializeField]
        private NetGhostChannel _channel;

        [SerializeField]
        private NetWaveRelay _relay;

        [SerializeField]
        private HudRoot _hud;

        [SerializeField]
        private GameData _data;

        private void Start()
        {
            if (_session.Mode == NetMode.Offline)
            {
                return;
            }

            var enemies = new NetEnemyWiring(_burrows, _bosses, _ghosts, (_channel, _relay));
            if (_session.Mode == NetMode.Server)
            {
                _bootstrap.Targets.Remove(_scenePlayer.transform);
                _scenePlayer.gameObject.SetActive(false);
                enemies.BindServer(_session.Manager);
            }
            else
            {
                enemies.BindClient(_session.Manager, new HudPresenter(_hud, _data));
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
