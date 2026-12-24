namespace ALS.Enemies
{
    internal static class LungeMoves
    {
        internal static AlienIntent For(LungeCycle cycle, bool hasStruck)
        {
            if (cycle.Phase == LungePhase.WindUp)
            {
                return AlienIntent.Wait.During(AttackPhase.WindUp);
            }

            if (cycle.Phase == LungePhase.Recover && !hasStruck)
            {
                return AlienIntent.Wait.During(AttackPhase.Cooldown);
            }

            var strike = hasStruck ? AlienStrike.Now : AlienStrike.None;
            var dash = new AlienIntent(AlienMove.Dash, 1f, strike, cycle.Velocity);
            return dash.Showing(AlienForm.Plain, AlienCue.Lunge).During(AttackPhase.Strike);
        }
    }
}
