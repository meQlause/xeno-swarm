using UnityEngine;

namespace ALS.Enemies
{
    [CreateAssetMenu(menuName = "ALS/Boss Feel Data", fileName = "BossFeel")]
    public class BossFeelData : ScriptableObject
    {
        [SerializeField]
        private float _frequency = 1.4f;

        [SerializeField]
        private float _damping = 0.55f;

        [SerializeField]
        private float _anticipationPitch = -12f;

        [SerializeField]
        private float _anticipationLift = 0.5f;

        [SerializeField]
        private float _roarPitch = -22f;

        [SerializeField]
        private float _roarLift = 0.35f;

        [SerializeField]
        private float _slamPitch = 9f;

        [SerializeField]
        private float _slamDrop = 0.3f;

        public float Frequency => _frequency;

        public float Damping => _damping;

        public float AnticipationPitch => _anticipationPitch;

        public float AnticipationLift => _anticipationLift;

        public float RoarPitch => _roarPitch;

        public float RoarLift => _roarLift;

        public float SlamPitch => _slamPitch;

        public float SlamDrop => _slamDrop;
    }
}
