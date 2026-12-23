using ALS.Combat;
using ALS.Core;
using ALS.Enemies;
using ALS.Net;
using ALS.Player;
using ALS.UI;
using ALS.Weapons;
using Unity.Netcode;

namespace ALS.Game
{
    public class NetClientWiring
    {
        private readonly NetCombatLinks _combat;
        private readonly WaveArsenal _arsenal;
        private readonly NetTeamClient _team;
        private readonly NetWeaponClient _weapons;
        private readonly WaveProgress _progress;
        private NetShotClient _shots;

        public NetClientWiring(
            NetCombatLinks combat,
            WaveProgress progress,
            (HudRoot Hud, GameData Data) ui,
            WaveArsenal arsenal
        )
        {
            _combat = combat;
            _arsenal = arsenal;
            _progress = progress;
            _team = new NetTeamClient(combat.Team, ui.Hud, ui.Data, progress);
            _weapons = new NetWeaponClient(combat.Fire, arsenal, ui.Hud, ui.Data);
        }

        public void Bind(NetworkManager manager, PlayerController player, HealthComponent health, GhostField ghosts)
        {
            _combat.Fire.BindClient(manager);
            _combat.Team.BindClient(manager);
            _shots = new NetShotClient(_combat, player, _arsenal);
            _shots.Bind(_progress.Stats);
            var own = (player.GetComponent<PlayerMelee>(), player.GetComponent<DodgeController>());
            new NetAbilityClient(_combat, own, ghosts).Bind();
            _team.Bind(manager, health.Health);
            _team.BindWeaponCards(BuildWeaponCard);
            _weapons.Bind();
        }

        public void Reset()
        {
            _team.Reset();
            _weapons.Reset();
        }

        public void Add(NetPlayerAvatar avatar)
        {
            _team.Add(avatar);
            _shots.Add(avatar);
        }

        public void Remove(NetPlayerAvatar avatar)
        {
            _team.Remove(avatar);
            _shots.Remove(avatar);
        }

        public void ReplaySceneHealth(Health sceneHealth) => _team.ReplaySceneHealth(sceneHealth);

        private CardData BuildWeaponCard(WeaponOffer offer)
        {
            var weapon = _arsenal.Catalog.Heavies[offer.CatalogIndex];
            return _arsenal.Flow.Choice.BuildCard(weapon, (Rarity)offer.Rarity);
        }
    }
}
