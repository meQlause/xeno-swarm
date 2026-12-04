using UnityEngine;

namespace ALS.Enemies
{
    [CreateAssetMenu(menuName = "ALS/Crawler Feel Data", fileName = "CrawlerFeel")]
    public class CrawlerFeelData : ScriptableObject
    {
        [SerializeField]
        private float _speedVariation = 0.1f;

        [SerializeField]
        private float _scaleVariation = 0.08f;

        [SerializeField]
        private float _clipSpeed = 3.5f;

        [SerializeField]
        private float _acceleration = 25f;

        [SerializeField]
        private float _rollMaxDegrees = 12f;

        [SerializeField]
        private float _rollReferenceYawRate = 360f;

        [SerializeField]
        private float _rollFrequency = 4f;

        [SerializeField]
        private float _rollDamping = 0.7f;

        [SerializeField]
        private float _emergeDepth = 0.6f;

        [SerializeField]
        private float _emergeFrequency = 2.5f;

        [SerializeField]
        private float _emergeDamping = 0.5f;

        [SerializeField]
        private float _windUpBackoff = 0.2f;

        [SerializeField]
        private float _lungeDistance = 0.6f;

        [SerializeField]
        private float _lungeSeconds = 0.12f;

        [SerializeField]
        private float _recoverSeconds = 0.3f;

        [SerializeField]
        private float _settleSeconds = 1.2f;

        [SerializeField]
        private float _punchScale = 0.15f;

        [SerializeField]
        private float _punchFrequency = 5f;

        [SerializeField]
        private float _punchDamping = 0.4f;

        [SerializeField]
        private float _critPunchMultiplier = 2f;

        [SerializeField]
        private float _staggerSpeedScale = 0.4f;

        [SerializeField]
        private float _staggerSeconds = 0.15f;

        [SerializeField]
        private float _pushSeconds = 0.25f;

        [SerializeField]
        private float _launchSpeed = 4f;

        [SerializeField]
        private float _launchSeconds = 0.15f;

        [SerializeField]
        private float _launchSpinDegrees = 720f;

        [SerializeField]
        private float _launchGravity = 9.81f;

        public float SpeedVariation => _speedVariation;

        public float ScaleVariation => _scaleVariation;

        public float ClipSpeed => _clipSpeed;

        public float Acceleration => _acceleration;

        public float RollMaxDegrees => _rollMaxDegrees;

        public float RollReferenceYawRate => _rollReferenceYawRate;

        public float RollFrequency => _rollFrequency;

        public float RollDamping => _rollDamping;

        public float EmergeDepth => _emergeDepth;

        public float EmergeFrequency => _emergeFrequency;

        public float EmergeDamping => _emergeDamping;

        public float WindUpBackoff => _windUpBackoff;

        public float LungeDistance => _lungeDistance;

        public float LungeSeconds => _lungeSeconds;

        public float RecoverSeconds => _recoverSeconds;

        public float SettleSeconds => _settleSeconds;

        public float PunchScale => _punchScale;

        public float PunchFrequency => _punchFrequency;

        public float PunchDamping => _punchDamping;

        public float CritPunchMultiplier => _critPunchMultiplier;

        public float StaggerSpeedScale => _staggerSpeedScale;

        public float StaggerSeconds => _staggerSeconds;

        public float PushSeconds => _pushSeconds;

        public float LaunchSpeed => _launchSpeed;

        public float LaunchSeconds => _launchSeconds;

        public float LaunchSpinDegrees => _launchSpinDegrees;

        public float LaunchGravity => _launchGravity;
    }
}
