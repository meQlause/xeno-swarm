using UnityEngine;

namespace ALS.Enemies
{
    internal sealed class BurrowerBehaviour : AlienBehaviour
    {
        private readonly BurrowTuning _tuning;
        private readonly BurrowCycle _cycle;
        private readonly AlienWorld _world;
        private Vector3 _position;

        internal BurrowerBehaviour(BurrowTuning tuning, AlienWorld world)
        {
            _tuning = tuning;
            _world = world;
            _cycle = new BurrowCycle(tuning);
            _cycle.Told += () => _world.TellAmbush(_position, _tuning.TellSeconds);
        }

        internal override void Reset() => _cycle.Reset();

        internal override AlienIntent Think(AlienSense sense)
        {
            _position = sense.Position;
            if (_cycle.Tick(sense.DeltaTime, sense.Distance))
            {
                var eruption = new AlienIntent(AlienMove.Hold, 1f, AlienStrike.Now, default);
                return eruption.Showing(AlienForm.Plain, AlienCue.Emerge).During(AttackPhase.Strike);
            }

            return _cycle.Phase switch
            {
                BurrowPhase.Tunnel => Tunnel(),
                BurrowPhase.Tell => Tell(),
                BurrowPhase.Dive => AlienIntent.Wait.Showing(AlienForm.Plain, AlienCue.Submerge),
                _ => AlienIntent.Attack.Showing(AlienForm.Plain, AlienCue.Emerge),
            };
        }

        private static AlienIntent Tell()
        {
            return AlienIntent.Wait.Showing(AlienForm.Buried, AlienCue.Submerge).During(AttackPhase.WindUp);
        }

        private AlienIntent Tunnel()
        {
            var move = new AlienIntent(AlienMove.Chase, _tuning.TunnelSpeedScale, AlienStrike.None, default);
            return move.Showing(AlienForm.Buried, AlienCue.Submerge);
        }
    }
}
