using UnityEngine;

namespace ALS.Enemies
{
    internal sealed class MimicBehaviour : AlienBehaviour
    {
        private readonly MimicTuning _tuning;
        private readonly DisguiseRule _disguise;
        private readonly LungeCycle _cycle;

        internal MimicBehaviour(MimicTuning tuning)
        {
            _tuning = tuning;
            _disguise = new DisguiseRule(tuning);
            _cycle = new LungeCycle(tuning.Lunge);
        }

        internal override void Reset()
        {
            _disguise.Reset();
            _cycle.Reset();
            TakeAlarm();
        }

        internal override AlienIntent Think(AlienSense sense)
        {
            _disguise.Tick(sense.DeltaTime, sense.Distance, TakeAlarm());
            return _disguise.Phase switch
            {
                DisguisePhase.Hidden => AlienIntent.Wait.Showing(AlienForm.Disguised, AlienCue.Disguised),
                DisguisePhase.Transforming => AlienIntent.Wait.Showing(AlienForm.Plain, AlienCue.Transform),
                _ => Hunt(sense),
            };
        }

        internal override float DamageScale(Vector3 facing, Vector3 hitDirection)
        {
            return _cycle.Phase == LungePhase.Recover ? _tuning.WeakScale : 1f;
        }

        private AlienIntent Hunt(AlienSense sense)
        {
            var hasStruck = _cycle.Tick(sense.DeltaTime, sense.ToTarget);
            return _cycle.Phase == LungePhase.Prowl ? AlienIntent.Attack : LungeMoves.For(_cycle, hasStruck);
        }
    }
}
