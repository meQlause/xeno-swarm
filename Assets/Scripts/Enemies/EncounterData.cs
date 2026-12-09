using UnityEngine;

namespace ALS.Enemies
{
    public class EncounterData : ScriptableObject
    {
        [SerializeField]
        [Min(1)]
        private int _count = 8;

        [SerializeField]
        [Min(0.05f)]
        private float _intervalSeconds = 0.5f;

        [SerializeField]
        private float[] _schedule;

        [SerializeField]
        private float _duration;

        public EncounterRun CreateRun()
        {
            return new EncounterRun(_count, _intervalSeconds, _schedule, _duration);
        }
    }
}
