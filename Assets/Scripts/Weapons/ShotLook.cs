using UnityEngine;

namespace ALS.Weapons
{
    [CreateAssetMenu(menuName = "ALS/Shot Look", fileName = "ShotLook")]
    public class ShotLook : ScriptableObject
    {
        [SerializeField]
        private ParticleSystem _muzzle;

        [SerializeField]
        private ParticleSystem _impact;

        [SerializeField]
        private ParticleSystem _ignitedImpact;

        [SerializeField]
        private ParticleSystem _blast;

        [SerializeField]
        private ParticleSystem _stream;

        [SerializeField]
        private LightningArc _arc;

        [SerializeField]
        private Material _trail;

        [SerializeField]
        private GameObject _body;

        public ParticleSystem Muzzle => _muzzle;

        public ParticleSystem Impact => _impact;

        public ParticleSystem IgnitedImpact => _ignitedImpact;

        public ParticleSystem Blast => _blast;

        public ParticleSystem Stream => _stream;

        public LightningArc Arc => _arc;

        public Material Trail => _trail;

        public GameObject Body => _body;
    }
}
