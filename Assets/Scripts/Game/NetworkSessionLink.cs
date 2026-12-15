using ALS.Combat;
using ALS.Enemies;
using ALS.Net;
using ALS.Player;
using ALS.Progression;
using ALS.UI;
using UnityEngine;

namespace ALS.Game
{
    [DefaultExecutionOrder(LinkOrder)]
    public class NetworkSessionLink : MonoBehaviour
    {
        private const int LinkOrder = 100;

        private NetServerWiring _server;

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
        private NetCombatLinks _combat;

        [SerializeField]
        private XpOrbField _orbs;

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

            _sceneHealth.IsProtectedFromPlayers = true;
            var enemies = new NetEnemyWiring(_burrows, _bosses, _ghosts, (_channel, _relay, _combat.Hits));
            if (_session.Mode == NetMode.Server)
            {
                _bootstrap.Targets.Remove(_scenePlayer.transform);
                _scenePlayer.gameObject.SetActive(false);
                enemies.BindServer(_session.Manager);
                _server = new NetServerWiring(_bootstrap.Progress, _combat);
                _server.Bind(_session.Manager);
            }
            else
            {
                enemies.BindClient(_session.Manager, new HudPresenter(_hud, _data));
                _orbs.enabled = false;
                var client = new NetClientWiring(_combat, _bootstrap.Progress, _hud, _data);
                client.Bind(_session.Manager, _scenePlayer, _sceneHealth);
            }

            _session.Roster.Added += OnAvatarAdded;
            _session.Roster.Removed += OnAvatarRemoved;
        }

        private void Update() => _server?.Tick(Time.deltaTime);

        private void OnAvatarAdded(NetPlayerAvatar avatar)
        {
            _server?.Add(avatar);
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
            _server?.Remove(avatar);
            _bootstrap.Targets.Remove(avatar.transform);
        }

        private void MirrorHealth(int current, int maximum)
        {
            _sceneHealth.Health.Mirror(current);
        }
    }
}
