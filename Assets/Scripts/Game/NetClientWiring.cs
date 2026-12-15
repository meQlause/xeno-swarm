using ALS.Combat;
using ALS.Net;
using ALS.Player;
using ALS.UI;
using Unity.Netcode;

namespace ALS.Game
{
    public class NetClientWiring
    {
        private readonly NetCombatLinks _combat;
        private readonly NetTeamClient _team;

        public NetClientWiring(NetCombatLinks combat, WaveProgress progress, HudRoot hud, GameData data)
        {
            _combat = combat;
            _team = new NetTeamClient(combat.Team, hud, data, progress);
        }

        public void Bind(NetworkManager manager, PlayerController player, HealthComponent health)
        {
            _combat.Fire.BindClient(manager);
            _combat.Team.BindClient(manager);
            new NetShotClient(_combat, player).Bind();
            _team.Bind(manager, health.Health);
        }

        public void Reset() => _team.Reset();

        public void Add(NetPlayerAvatar avatar) => _team.Add(avatar);

        public void Remove(NetPlayerAvatar avatar) => _team.Remove(avatar);

        public void ReplaySceneHealth(Health sceneHealth) => _team.ReplaySceneHealth(sceneHealth);
    }
}
