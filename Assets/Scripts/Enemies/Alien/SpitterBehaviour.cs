namespace ALS.Enemies
{
    internal sealed class SpitterBehaviour : AlienBehaviour
    {
        private readonly StandoffTuning _tuning;
        private readonly StandoffRule _rule;

        internal SpitterBehaviour(StandoffTuning tuning)
        {
            _tuning = tuning;
            _rule = new StandoffRule(tuning);
        }

        internal override void Reset() => _rule.Reset();

        internal override AlienIntent Think(AlienSense sense)
        {
            if (!_rule.Tick(sense.DeltaTime, sense.Distance))
            {
                return AlienIntent.Attack;
            }

            var retreat = new AlienIntent(AlienMove.Retreat, _tuning.SpeedScale, AlienStrike.None, default);
            return retreat.Showing(AlienForm.Plain, AlienCue.Retreat);
        }
    }
}
