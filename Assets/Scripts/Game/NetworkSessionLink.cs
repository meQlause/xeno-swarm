using ALS.Combat;
using ALS.Core;
using ALS.Enemies;
using ALS.Map;
using ALS.Net;
using ALS.Player;
using ALS.Progression;
using ALS.UI;
using Unity.Cinemachine;
using UnityEngine;

namespace ALS.Game
{
    [DefaultExecutionOrder(LinkOrder)]
    public class NetworkSessionLink : MonoBehaviour
    {
        private const int LinkOrder = 100;

        private NetServerWiring _server;
        private NetClientWiring _client;
        private NetLifeServer _life;
        private NetRunReset _reset;
        private NetLifeClient _lifeClient;
        private NetTeammateHud _teammates;
        private NetConnectScreen _connect;

        [SerializeField]
        private GameBootstrap _bootstrap;

        [SerializeField]
        private NetSessionHost _session;

        [SerializeField]
        private PlayerController _scenePlayer;

        [SerializeField]
        private HealthComponent _sceneHealth;

        [SerializeField]
        private PlayerRegen _sceneRegen;

        [SerializeField]
        private CinemachineCamera _camera;

        [SerializeField]
        private BurrowSpawner _burrows;

        [SerializeField]
        private BossSpawner _bosses;

        [SerializeField]
        private GhostField _ghosts;

        [SerializeField]
        private PropField _props;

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
                BindServer(enemies);
            }
            else
            {
                BindClient(enemies);
            }

            _session.Roster.Added += OnAvatarAdded;
            _session.Roster.Removed += OnAvatarRemoved;
        }

        private void Update()
        {
            _server?.Tick(Time.deltaTime);
            _reset?.Tick(Time.deltaTime);
            _connect?.Tick(Time.unscaledDeltaTime);
        }

        private void BindServer(NetEnemyWiring enemies)
        {
            _bootstrap.Targets.Remove(_scenePlayer.transform);
            _scenePlayer.gameObject.SetActive(false);
            enemies.BindServer(_session.Manager);
            _props.SetAuthority(PropAuthority.Server);
            _props.BarrelDetonated += _relay.PublishBarrel;
            var arsenal = _bootstrap.GetComponent<WaveArsenal>();
            _server = new NetServerWiring(_bootstrap.Progress, _combat, arsenal, _burrows.Director);
            _server.Bind(_session.Manager);
            _life = new NetLifeServer(_bootstrap.Targets, _burrows.Director, _data.RespawnGraceSeconds);
            _life.Bind();
            _life.Wiped += OnWiped;
            var pieces = (_burrows, _bosses, _orbs, _bootstrap.Progress);
            _reset = new NetRunReset(_bootstrap.Flow, pieces, (_server, _life, _relay), _data.SessionResetDelaySeconds);
        }

        private void BindClient(NetEnemyWiring enemies)
        {
            enemies.BindClient(_session.Manager, new HudPresenter(_hud, _data));
            _bootstrap.Flow.EnterCoop();
            _props.SetAuthority(PropAuthority.Client);
            _relay.BarrelReceived += _props.Detonate;
            _orbs.enabled = false;
            _sceneRegen.enabled = false;
            var arsenal = _bootstrap.GetComponent<WaveArsenal>();
            _client = new NetClientWiring(_combat, _bootstrap.Progress, (_hud, _data), arsenal);
            _client.Bind(_session.Manager, _scenePlayer, _sceneHealth, _ghosts);
            var parent = _hud.TeamNote.transform.parent;
            var note = TeamNoteView.Create(parent);
            _connect = new NetConnectScreen(_session.Manager, parent, _session.Launch);
            var spectate = new NetSpectate(_camera);
            _lifeClient = new NetLifeClient(_bootstrap.Targets, _scenePlayer, spectate, (note, _data.SpectateNote));
            var radar = _hud.GetComponentInChildren<WaveRadar>(true);
            radar.WatchGhosts(_ghosts);
            _teammates = new NetTeammateHud(TeammateHudView.Create(parent), radar, _data);
            _relay.GameOverReceived += _bootstrap.Flow.EndNetRun;
            _relay.RestartReceived += OnRestartReceived;
        }

        private void OnWiped()
        {
            var stats = _bootstrap.Flow.Stats;
            _relay.PublishGameOver(stats.Wave, stats.Kills, stats.Seconds);
            _bootstrap.Flow.EndRun();
            _reset.Begin();
        }

        private void OnRestartReceived()
        {
            _bootstrap.Flow.Restart();
            _client.Reset();
            _ghosts.ClearAll();
        }

        private void OnAvatarAdded(NetPlayerAvatar avatar)
        {
            Debug.Log("[Net] avatar added, owner client " + avatar.OwnerClientId + ", local=" + avatar.IsOwner);
            _server?.Add(avatar);
            _client?.Add(avatar);
            _life?.Add(avatar);
            _lifeClient?.Add(avatar);
            _teammates?.Add(avatar);
            if (!avatar.IsOwner)
            {
                return;
            }

            avatar.Follow(_scenePlayer.transform);
            _scenePlayer.Teleport(avatar.SpawnPoint);
            _sceneHealth.ResetHealth(avatar.MaxHealth);
            _client?.ReplaySceneHealth(_sceneHealth.Health);
            avatar.Health.Health.Changed += MirrorHealth;
        }

        private void OnAvatarRemoved(NetPlayerAvatar avatar)
        {
            _server?.Remove(avatar);
            _client?.Remove(avatar);
            _life?.Remove(avatar);
            _lifeClient?.Remove(avatar);
            _teammates?.Remove(avatar);
        }

        private void MirrorHealth(int current, int maximum)
        {
            _sceneHealth.Health.Mirror(current);
        }
    }
}
