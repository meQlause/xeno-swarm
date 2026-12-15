using ALS.Combat;
using ALS.Core;
using ALS.Net;
using ALS.Weapons;
using Unity.Netcode;

namespace ALS.Game
{
    public class NetServerWiring
    {
        private readonly NetCombatLinks _combat;
        private readonly NetShotServer _shots;
        private readonly NetTeamServer _team;

        public NetServerWiring(WaveProgress progress, NetCombatLinks combat)
        {
            var random = new UnityRandomSource();
            var services = new WeaponServices(new DamageRules(random), random, progress.Stats, null);
            _combat = combat;
            _shots = new NetShotServer(combat, services);
            _team = new NetTeamServer(progress, combat.Team, random);
        }

        public void Bind(NetworkManager manager)
        {
            _combat.Fire.BindServer(manager);
            _combat.Team.BindServer(manager);
            _shots.Bind();
            _team.Bind();
        }

        public void Reset() => _team.Reset();

        public void Add(NetPlayerAvatar avatar)
        {
            _shots.Add(avatar);
            _team.Add(avatar);
        }

        public void Remove(NetPlayerAvatar avatar)
        {
            _shots.Remove(avatar);
            _team.Remove(avatar);
        }

        public void Tick(float deltaTime)
        {
            _shots.Tick(deltaTime);
            _team.Tick(deltaTime);
        }
    }
}
