namespace ALS.Enemies
{
    internal sealed class StalkerBehaviour : AlienBehaviour
    {
        private readonly StalkerTuning _tuning;
        private readonly LungeCycle _cycle;
        private float _side = 1f;
        private float _revealLeft;

        internal StalkerBehaviour(StalkerTuning tuning)
        {
            _tuning = tuning;
            _cycle = new LungeCycle(tuning.Lunge);
        }

        internal override void Reset()
        {
            _cycle.Reset();
            _side = -_side;
            _revealLeft = 0f;
            TakeAlarm();
        }

        internal override AlienIntent Think(AlienSense sense)
        {
            var hasStruck = _cycle.Tick(sense.DeltaTime, sense.ToTarget);
            _revealLeft = TakeAlarm() ? _tuning.RevealSeconds : _revealLeft - sense.DeltaTime;
            return _cycle.Phase == LungePhase.Prowl ? Prowl(sense) : LungeMoves.For(_cycle, hasStruck);
        }

        private AlienIntent Prowl(AlienSense sense)
        {
            var form = _revealLeft > 0f ? AlienForm.Plain : AlienForm.Cloaked;
            var isFar = sense.Distance > _tuning.Lunge.Range;
            var heading = OrbitRule.Heading(sense.ToTarget, _tuning.OrbitRadius, _side);
            var move = isFar ? AlienMove.Chase : AlienMove.GoTo;
            return new AlienIntent(move, 1f, AlienStrike.None, sense.Position + heading).Showing(form, AlienCue.Prowl);
        }
    }
}
