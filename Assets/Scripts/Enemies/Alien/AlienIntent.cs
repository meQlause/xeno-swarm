using UnityEngine;

namespace ALS.Enemies
{
    internal readonly struct AlienIntent
    {
        internal AlienIntent(AlienMove move, float speedScale, AlienStrike strike, Vector3 point)
            : this()
        {
            Move = move;
            SpeedScale = speedScale;
            Strike = strike;
            Point = point;
        }

        private AlienIntent(AlienIntent source, AlienForm form, AlienCue cue, AttackPhase phase)
        {
            Move = source.Move;
            SpeedScale = source.SpeedScale;
            Strike = source.Strike;
            Point = source.Point;
            Form = form;
            Cue = cue;
            Phase = phase;
        }

        internal static AlienIntent Attack => new AlienIntent(AlienMove.Chase, 1f, AlienStrike.Standard, default);

        internal static AlienIntent Wait => new AlienIntent(AlienMove.Hold, 1f, AlienStrike.None, default);

        internal AlienMove Move { get; }

        internal float SpeedScale { get; }

        internal AlienStrike Strike { get; }

        internal Vector3 Point { get; }

        internal AlienForm Form { get; }

        internal AlienCue Cue { get; }

        internal AttackPhase Phase { get; }

        internal AlienIntent Showing(AlienForm form, AlienCue cue) => new AlienIntent(this, form, cue, Phase);

        internal AlienIntent Toward(Vector3 point)
        {
            return Move == AlienMove.Chase
                ? new AlienIntent(Move, SpeedScale, Strike, point).Showing(Form, Cue).During(Phase)
                : this;
        }

        internal AlienIntent During(AttackPhase phase) => new AlienIntent(this, Form, Cue, phase);
    }
}
