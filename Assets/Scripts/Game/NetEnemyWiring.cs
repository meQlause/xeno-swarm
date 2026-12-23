using ALS.Core;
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
        private readonly NetHitRelay _hits;
        private readonly NetCueChannel _cues = new NetCueChannel();

        public NetEnemyWiring(
            BurrowSpawner burrows,
            BossSpawner bosses,
            GhostField ghosts,
            (NetGhostChannel Channel, NetWaveRelay Relay, NetHitRelay Hits) links
        )
        {
            _burrows = burrows;
            _bosses = bosses;
            _ghosts = ghosts;
            _channel = links.Channel;
            _relay = links.Relay;
            _hits = links.Hits;
        }

        public void BindServer(NetworkManager manager)
        {
            _channel.BindServer(manager, new GhostCollector(_burrows, _bosses).Collect);
            _relay.BindServer(manager);
            _hits.BindServer(manager);
            _cues.BindServer(manager);
            _bosses.Created += boss => boss.Signals.Cued += _cues.Publish;
            _burrows.CrawlerHit += (id, info) => _hits.Publish(new HitReport(id, info.Amount, info.IsCrit));
            _bosses.Damaged += info => _hits.Publish(new HitReport(GhostFrame.BossId, info.Amount, info.IsCrit));
            _burrows.Director.WaveStarted += (wave, _) => _relay.PublishWave(wave);
            _bosses.Created += boss => boss.Health.Changed += (current, _) => _relay.PublishBossHealth(current);
        }

        public void BindClient(NetworkManager manager, HudPresenter presenter)
        {
            _burrows.IsSimulating = false;
            _ghosts.Bind(new PrefabSpawner());
            _channel.BindClient(manager, _ghosts.Apply);
            _relay.BindClient(manager);
            _hits.BindClient(manager);
            _cues.BindClient(manager);
            _cues.CueReceived += _ghosts.ShowBossCue;
            _hits.HitReceived += _ghosts.ShowHit;
            _ghosts.HitShown += presenter.ShowDamage;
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
