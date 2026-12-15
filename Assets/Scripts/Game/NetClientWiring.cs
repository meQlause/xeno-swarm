using ALS.Combat;
using ALS.Player;
using ALS.UI;
using Unity.Netcode;

namespace ALS.Game
{
    public class NetClientWiring
    {
        private readonly NetCombatLinks _combat;
        private readonly WaveProgress _progress;
        private readonly HudRoot _hud;
        private readonly GameData _data;

        public NetClientWiring(NetCombatLinks combat, WaveProgress progress, HudRoot hud, GameData data)
        {
            _combat = combat;
            _progress = progress;
            _hud = hud;
            _data = data;
        }

        public void Bind(NetworkManager manager, PlayerController player, HealthComponent health)
        {
            _combat.Fire.BindClient(manager);
            _combat.Team.BindClient(manager);
            new NetShotClient(_combat, player).Bind();
            new NetTeamClient(_combat.Team, _hud, _data, _progress).Bind(manager, health.Health);
        }
    }
}
