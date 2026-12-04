using ALS.Player;
using ALS.UI;
using ALS.Weapons;

namespace ALS.Game
{
    public class PlayerWiring
    {
        private readonly HudRoot _hud;

        public PlayerWiring(HudRoot hud)
        {
            _hud = hud;
        }

        public void Bind(WeaponMount weapon, PlayerVisuals visuals, DodgeController dodge)
        {
            weapon.Fired += visuals.Recoil;
            dodge.PhaseChanged += visuals.OnPhase;
            dodge.CooldownChanged += _hud.Dodge.SetCooldown;
        }
    }
}
