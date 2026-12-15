using ALS.Enemies;
using ALS.Net;
using ALS.Progression;

namespace ALS.Game
{
    public class NetRunReset
    {
        private readonly RunFlow _flow;
        private readonly BurrowSpawner _burrows;
        private readonly BossSpawner _bosses;
        private readonly XpOrbField _orbs;
        private readonly WaveProgress _progress;
        private readonly NetServerWiring _server;
        private readonly NetLifeServer _life;
        private readonly NetWaveRelay _relay;
        private readonly PickTimer _timer;

        public NetRunReset(
            RunFlow flow,
            (BurrowSpawner Burrows, BossSpawner Bosses, XpOrbField Orbs, WaveProgress Progress) world,
            (NetServerWiring Server, NetLifeServer Life, NetWaveRelay Relay) net,
            float delaySeconds
        )
        {
            _flow = flow;
            _burrows = world.Burrows;
            _bosses = world.Bosses;
            _orbs = world.Orbs;
            _progress = world.Progress;
            _server = net.Server;
            _life = net.Life;
            _relay = net.Relay;
            _timer = new PickTimer(delaySeconds);
        }

        public void Begin() => _timer.Start();

        public void Tick(float deltaTime)
        {
            if (_timer.Tick(deltaTime))
            {
                Run();
            }
        }

        private void Run()
        {
            UnityEngine.Debug.Log("[Net] run reset after game over");
            _relay.PublishRestart();
            _flow.Restart();
            _bosses.Dismiss();
            _burrows.ResetRun();
            _burrows.Director.Reset();
            _orbs.Clear();
            _progress.Stats.Reset();
            _server.Reset();
            _progress.Tracker.Reset();
            _life.Restart();
        }
    }
}
