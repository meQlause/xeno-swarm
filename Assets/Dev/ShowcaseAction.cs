using UnityEngine;

namespace ALS.Dev
{
    [System.Serializable]
    public class ShowcaseAction
    {
        [SerializeField]
        private string _clip;

        [SerializeField]
        private int _repeat = 1;

        [SerializeField]
        private float _interval = 0.125f;

        [SerializeField]
        private AudioClip[] _sfx;

        [SerializeField]
        private GameObject _vfx;

        [SerializeField]
        private string _socket;

        [SerializeField]
        private float _delay;

        [SerializeField]
        private GameObject _projectile;

        [SerializeField]
        private float _projectileSpeed = 30f;

        public string Clip => _clip;
        public int Repeat => _repeat;
        public float Interval => _interval;
        public AudioClip[] Sfx => _sfx;
        public GameObject Vfx => _vfx;
        public string Socket => _socket;
        public float Delay => _delay;
        public GameObject Projectile => _projectile;
        public float ProjectileSpeed => _projectileSpeed;
    }
}
