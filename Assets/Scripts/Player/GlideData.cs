using UnityEngine;

namespace ALS.Player
{
    [CreateAssetMenu(menuName = "ALS/Glide Data", fileName = "GlideData")]
    public class GlideData : ScriptableObject
    {
        [Header("Gate")]
        [SerializeField]
        private float _enterAngle = 60f;

        [SerializeField]
        private float _exitAngle = 45f;

        [SerializeField]
        private float _enterSpeed = 2.6f;

        [SerializeField]
        private float _exitSpeed = 1.6f;

        [SerializeField]
        private float _slowHoldSeconds = 0.12f;

        [Header("Transition")]
        [SerializeField]
        private float _blendFrequency = 2.2f;

        [SerializeField]
        private float _blendDamping = 0.85f;

        [SerializeField]
        private float _turnFrequency = 2.8f;

        [SerializeField]
        private float _turnDamping = 0.75f;

        [Header("Hover")]
        [SerializeField]
        private float _height = 0.28f;

        [SerializeField]
        private float _bobHeight = 0.03f;

        [SerializeField]
        private float _bobRate = 1.3f;

        [SerializeField]
        private float _leanDegrees = 16f;

        [SerializeField]
        private float _leanPivotHeight = 0.9f;

        [SerializeField]
        private float _spineCounter = 0.85f;

        [Header("Legs")]
        [SerializeField]
        private float _thighRaise = 22f;

        [SerializeField]
        private float _kneeBend = 38f;

        [SerializeField]
        private float _legStagger = 14f;

        [SerializeField]
        private float _legTrail = 10f;

        [SerializeField]
        private float _footTilt = 18f;

        [SerializeField]
        private float _legSway = 3f;

        [Header("Jets")]
        [SerializeField]
        private ParticleSystem _plumePrefab;

        [SerializeField]
        private float _nozzleDrop = 0.1f;

        public float EnterAngle => _enterAngle;

        public float ExitAngle => _exitAngle;

        public float EnterSpeed => _enterSpeed;

        public float ExitSpeed => _exitSpeed;

        public float SlowHoldSeconds => _slowHoldSeconds;

        public float BlendFrequency => _blendFrequency;

        public float BlendDamping => _blendDamping;

        public float TurnFrequency => _turnFrequency;

        public float TurnDamping => _turnDamping;

        public float Height => _height;

        public float BobHeight => _bobHeight;

        public float BobRate => _bobRate;

        public float LeanDegrees => _leanDegrees;

        public float LeanPivotHeight => _leanPivotHeight;

        public float SpineCounter => _spineCounter;

        public float ThighRaise => _thighRaise;

        public float KneeBend => _kneeBend;

        public float LegStagger => _legStagger;

        public float LegTrail => _legTrail;

        public float FootTilt => _footTilt;

        public float LegSway => _legSway;

        public ParticleSystem PlumePrefab => _plumePrefab;

        public float NozzleDrop => _nozzleDrop;
    }
}
