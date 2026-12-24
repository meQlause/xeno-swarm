using ALS.Core;
using ALS.Feedback;
using ALS.Player;
using ALS.UI;
using ALS.Weapons;

namespace ALS.Game
{
    public class PlayerWiring
    {
        private readonly HudRoot _hud;
        private readonly JetFx _jetFx;
        private readonly LandingDust _landingDust;
        private readonly WeaponHeatFx _heatFx;

        public PlayerWiring(HudRoot hud, JetFx jetFx, LandingDust landingDust, WeaponHeatFx heatFx)
        {
            _hud = hud;
            _jetFx = jetFx;
            _landingDust = landingDust;
            _heatFx = heatFx;
        }

        public void BindPools(ISpawner spawner, int dustPoolSize)
        {
            _jetFx.Bind(spawner, dustPoolSize);
            _landingDust.Bind(spawner, dustPoolSize);
            _heatFx.Bind(spawner);
        }

        public void Bind(WeaponMount weapon, PlayerVisuals visuals, DodgeController dodge, JumpController jump)
        {
            weapon.Fired += visuals.Recoil;
            visuals.HoldMuzzle(weapon.Muzzle);
            dodge.PhaseChanged += visuals.OnPhase;
            dodge.PlantChanged += visuals.OnPlant;
            dodge.ChargeChanged += _hud.Dodge.SetCharge;
            jump.PhaseChanged += visuals.OnPhase;
            jump.ChargeChanged += _hud.Jump.SetCharge;
        }
    }
}
