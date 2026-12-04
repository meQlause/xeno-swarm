using ALS.Player;
using ALS.UI;
using ALS.Weapons;

namespace ALS.Game
{
    public static class HeatWiring
    {
        public static void Bind(HeatGauge heat, WeaponHeatFx heatFx, PlayerVisuals visuals, HudRoot hud)
        {
            heat.HeatChanged += heatFx.SetHeat;
            heat.Overheated += heatFx.Overheat;
            heat.Overheated += visuals.BeginVent;
            heat.Overheated += () => hud.Overheat.SetLocked(true);
            heat.CooledDown += heatFx.CoolDown;
            heat.CooledDown += visuals.EndVent;
            heat.CooledDown += () => hud.Overheat.SetLocked(false);
        }
    }
}
