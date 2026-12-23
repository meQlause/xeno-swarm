using UnityEngine;

namespace ALS.Enemies
{
    internal abstract class AlienBehaviour
    {
        private bool _isAlarmed;

        internal virtual float TurnScale => 1f;

        internal void Alarm() => _isAlarmed = true;

        internal abstract void Reset();

        internal abstract AlienIntent Think(AlienSense sense);

        internal virtual float DamageScale(Vector3 facing, Vector3 hitDirection) => 1f;

        protected bool TakeAlarm()
        {
            var isAlarmed = _isAlarmed;
            _isAlarmed = false;
            return isAlarmed;
        }
    }
}
