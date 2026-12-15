using UnityEngine;

namespace ALS.Player
{
    [CreateAssetMenu(menuName = "ALS/Dodge Data", fileName = "DodgeData")]
    public class DodgeData : ScriptableObject
    {
        [SerializeField]
        private float _distance = 4f;

        [SerializeField]
        private float _airSeconds = 0.45f;

        [SerializeField]
        private float _rollPivotHeight = 0.9f;

        [SerializeField]
        private float _tuckScale = 0.75f;

        [SerializeField]
        private float _tuckEdge = 0.2f;

        [SerializeField]
        private float _anticipationSeconds = 0.04f;

        [SerializeField]
        private float _landingSeconds = 0.12f;

        [SerializeField]
        private float _cooldownSeconds = 2.5f;

        [SerializeField]
        private float _stickThreshold = 0.3f;

        [SerializeField]
        private float _plantHoldSeconds = 0.5f;

        [SerializeField]
        [Min(1)]
        private int _flickerCharges = 2;

        public int FlickerCharges => _flickerCharges;

        public float Distance => _distance;

        public float AirSeconds => _airSeconds;

        public float RollPivotHeight => _rollPivotHeight;

        public float TuckScale => _tuckScale;

        public float TuckEdge => _tuckEdge;

        public float StickThreshold => _stickThreshold;

        public float PlantHoldSeconds => _plantHoldSeconds;

        public DodgeTiming ToTiming()
        {
            return new DodgeTiming(_anticipationSeconds, _airSeconds, _landingSeconds, _cooldownSeconds);
        }
    }
}
