using ALS.Enemies;
using ALS.Net;
using Unity.Netcode;

namespace ALS.Game
{
    public class NetEnemyWiring
    {
        private readonly BurrowSpawner _burrows;
        private readonly BossSpawner _bosses;
        private readonly GhostField _ghosts;
        private readonly NetGhostChannel _channel;
        private readonly NetWaveRelay _relay;

        public NetEnemyWiring(
            BurrowSpawner burrows,
            BossSpawner bosses,
            GhostField ghosts,
            (NetGhostChannel Channel, NetWaveRelay Relay) links
        )
        {
            _burrows = burrows;
            _bosses = bosses;
            _ghosts = ghosts;
            _channel = links.Channel;
            _relay = links.Relay;
        }

        public void BindServer(NetworkManager manager)
        {
            _channel.BindServer(manager, new GhostCollector(_burrows, _bosses).Collect);
            _relay.BindServer(manager);
            _burrows.Director.WaveStarted += (wave, _) => _relay.PublishWave(wave);
            _bosses.Created += boss => boss.Health.Changed += (current, _) => _relay.PublishBossHealth(current);
        }

        public void BindClient(NetworkManager manager, HudPresenter presenter)
        {
            _burrows.IsSimulating = false;
            _ghosts.Bind(new PrefabSpawner());
            _channel.BindClient(manager, _ghosts.Apply);
            _relay.BindClient(manager);
            _relay.WaveReceived += wave => OnWave(wave, presenter);
            _relay.BossHealthReceived += _ghosts.MirrorBossHealth;
        }

        private void OnWave(int wave, HudPresenter presenter)
        {
            _ghosts.Wave = wave;
            presenter.ShowWave(wave);
        }
    }
}
