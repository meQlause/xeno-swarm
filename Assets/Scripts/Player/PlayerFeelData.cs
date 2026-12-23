using UnityEngine;

namespace ALS.Player
{
    [CreateAssetMenu(menuName = "ALS/Player Feel Data", fileName = "PlayerFeelData")]
    public class PlayerFeelData : ScriptableObject
    {
        [SerializeField]
        private float _recoilKick = 0.04f;

        [SerializeField]
        private float _recoilPitch = 5f;

        [SerializeField]
        private float _recoilFrequency = 6f;

        [SerializeField]
        private float _recoilDamping = 0.45f;

        [SerializeField]
        private float _recoilLimit = 1.5f;

        [SerializeField]
        private float _firingSpeedScale = 0.85f;

        [SerializeField]
        private float _leanMaxDegrees = 10f;

        [SerializeField]
        private float _leanReferenceAcceleration = 40f;

        [SerializeField]
        private float _leanFrequency = 3f;

        [SerializeField]
        private float _leanDamping = 0.6f;

        [SerializeField]
        private float _turnFrequency = 5f;

        [SerializeField]
        private float _turnDamping = 0.7f;

        [SerializeField]
        private float _flinchDegrees = 10f;

        [SerializeField]
        private float _flinchFrequency = 4f;

        [SerializeField]
        private float _flinchDamping = 0.4f;

        [SerializeField]
        private float _knockbackDistance = 0.3f;

        [SerializeField]
        private float _knockbackDecay = 12f;

        [SerializeField]
        private float _legClipSpeed = 6f;

        [SerializeField]
        private float _backClipSpeed = 3.25f;

        [SerializeField]
        private float _sideClipSpeed = 2.87f;

        [SerializeField]
        private GlideData _glide;

        [SerializeField]
        private RunData _run;

        [SerializeField]
        private float _ventPitch = -45f;

        [SerializeField]
        private float _ventRoll = 40f;

        [SerializeField]
        private float _ventFrequency = 7f;

        [SerializeField]
        private float _ventDamping = 0.55f;

        [SerializeField]
        private float _ventShakeDegrees = 4f;

        [SerializeField]
        private float _ventShakeFrequency = 110f;

        [SerializeField]
        private float _rackKickDegrees = 25f;

        [SerializeField]
        private float _reloadPitch = 32f;

        [SerializeField]
        private float _reloadRoll = -38f;

        [SerializeField]
        private float _reloadBumpDegrees = -12f;

        [SerializeField]
        private float _scaleFrequency = 5f;

        [SerializeField]
        private float _scaleDamping = 0.4f;

        [SerializeField]
        private Vector3 _crouchScale = new Vector3(1f, 0.9f, 1f);

        [SerializeField]
        private Vector3 _plantScale = new Vector3(1.04f, 0.88f, 1.04f);

        [SerializeField]
        private Vector3 _squashScale = new Vector3(1.08f, 0.85f, 1.08f);

        public float RecoilKick => _recoilKick;

        public float RecoilPitch => _recoilPitch;

        public float RecoilFrequency => _recoilFrequency;

        public float RecoilDamping => _recoilDamping;

        public float RecoilLimit => _recoilLimit;

        public float FiringSpeedScale => _firingSpeedScale;

        public float LeanMaxDegrees => _leanMaxDegrees;

        public float LeanReferenceAcceleration => _leanReferenceAcceleration;

        public float LeanFrequency => _leanFrequency;

        public float LeanDamping => _leanDamping;

        public float TurnFrequency => _turnFrequency;

        public float TurnDamping => _turnDamping;

        public float FlinchDegrees => _flinchDegrees;

        public float FlinchFrequency => _flinchFrequency;

        public float FlinchDamping => _flinchDamping;

        public float KnockbackDistance => _knockbackDistance;

        public float KnockbackDecay => _knockbackDecay;

        public float LegClipSpeed => _legClipSpeed;

        public float BackClipSpeed => _backClipSpeed;

        public float SideClipSpeed => _sideClipSpeed;

        public GlideData Glide => _glide;

        public RunData Run => _run;

        public float VentPitch => _ventPitch;

        public float VentRoll => _ventRoll;

        public float VentFrequency => _ventFrequency;

        public float VentDamping => _ventDamping;

        public float VentShakeDegrees => _ventShakeDegrees;

        public float VentShakeFrequency => _ventShakeFrequency;

        public float RackKickDegrees => _rackKickDegrees;

        public float ReloadPitch => _reloadPitch;

        public float ReloadRoll => _reloadRoll;

        public float ReloadBumpDegrees => _reloadBumpDegrees;

        public float ScaleFrequency => _scaleFrequency;

        public float ScaleDamping => _scaleDamping;

        public Vector3 CrouchScale => _crouchScale;

        public Vector3 PlantScale => _plantScale;

        public Vector3 SquashScale => _squashScale;
    }
}
