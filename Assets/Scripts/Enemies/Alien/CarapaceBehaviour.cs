using UnityEngine;

namespace ALS.Enemies
{
    internal sealed class CarapaceBehaviour : AlienBehaviour
    {
        private readonly ArmorTuning _tuning;
        private readonly FacingArmor _armor;

        internal CarapaceBehaviour(ArmorTuning tuning)
        {
            _tuning = tuning;
            _armor = new FacingArmor(tuning);
        }

        internal override float TurnScale => _tuning.TurnScale;

        internal override void Reset() => TakeAlarm();

        internal override AlienIntent Think(AlienSense sense)
        {
            var strike = _armor.IsFacing(sense.Forward, sense.ToTarget) ? AlienStrike.Standard : AlienStrike.None;
            return new AlienIntent(AlienMove.Chase, 1f, strike, default);
        }

        internal override float DamageScale(Vector3 facing, Vector3 hitDirection)
        {
            return _armor.Scale(facing, hitDirection);
        }
    }
}
