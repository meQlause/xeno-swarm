using ALS.Combat;
using ALS.Core;
using ALS.Enemies;
using ALS.Net;
using ALS.Weapons;
using Unity.Netcode;

namespace ALS.Game
{
    public class NetServerWiring
    {
        private readonly NetCombatLinks _combat;
        private readonly WaveArsenal _arsenal;
        private readonly WaveDirector _director;
        private readonly NetShotServer _shots;
        private readonly NetTeamServer _team;
        private readonly NetSupplyServer _supply;

        public NetServerWiring(WaveProgress progress, NetCombatLinks combat, WaveArsenal arsenal, WaveDirector director)
        {
            var random = new UnityRandomSource();
            var services = new WeaponServices(new DamageRules(random), random, progress.Stats, combat.transform);
            var pool = new WaveWeaponPool(arsenal.Catalog, random);
            _combat = combat;
            _arsenal = arsenal;
            _director = director;
            _shots = new NetShotServer(combat, services, arsenal);
            var cards = new TeamWeaponCards(pool, arsenal.Catalog, () => director.Wave);
            _team = new NetTeamServer(progress, combat.Team, random, cards);
            _supply = new NetSupplyServer(arsenal, _shots, combat.Fire, (pool, random, arsenal.Flow.IsWalkable));
        }

        public void Bind(NetworkManager manager)
        {
            _arsenal.Flow.EnterCoop();
            _combat.Fire.BindServer(manager);
            _combat.Team.BindServer(manager);
            _combat.Team.ClientConnected += _combat.Fire.SendPodTo;
            _shots.Bind();
            _team.Bind();
            _team.WeaponChosen += OnWeaponChosen;
            _supply.Bind(_director);
        }

        public void Reset()
        {
            _team.Reset();
            _shots.Reset();
            _supply.Reset();
        }

        public void Add(NetPlayerAvatar avatar)
        {
            _shots.Add(avatar);
            _team.Add(avatar);
            _supply.Add(avatar);
        }

        public void Remove(NetPlayerAvatar avatar)
        {
            _shots.Remove(avatar);
            _team.Remove(avatar);
            _supply.Remove(avatar);
        }

        public void Tick(float deltaTime)
        {
            _shots.Tick(deltaTime);
            _team.Tick(deltaTime);
            _supply.Tick();
        }

        private void OnWeaponChosen(ulong clientId, int catalogIndex)
        {
            _shots.Equip(clientId, _arsenal.Catalog.Heavies[catalogIndex]);
        }
    }
}
