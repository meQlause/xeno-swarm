using UnityEngine;

namespace ALS.Player
{
    [CreateAssetMenu(menuName = "ALS/Jump Data", fileName = "JumpData")]
    public class JumpData : ScriptableObject
    {
        [SerializeField]
        private float _peakHeight = 2.7f;

        [SerializeField]
        private float _airSeconds = 0.9f;

        [SerializeField]
        [Range(0.1f, 0.9f)]
        private float _riseFraction = 0.35f;

        [SerializeField]
        private float _landingSeconds = 0.12f;

        [SerializeField]
        private float _cooldownSeconds = 6f;

        [SerializeField]
        private float _reachHeight = 0.5f;

        public float PeakHeight => _peakHeight;

        public float RiseFraction => _riseFraction;

        public float ReachHeight => _reachHeight;

        public DodgeTiming ToTiming()
        {
            return new DodgeTiming(0f, _airSeconds, _landingSeconds, _cooldownSeconds);
        }
    }
}
