using UnityEngine;

namespace ALS.Progression
{
    [CreateAssetMenu(menuName = "ALS/Pickup", fileName = "Pickup")]
    public class PickupData : ScriptableObject
    {
        [SerializeField]
        private Currency _currency;

        [SerializeField]
        private GameObject _prefab;

        [SerializeField]
        [Min(1)]
        private int _cap = 48;

        [SerializeField]
        private float _height = 0.5f;

        [SerializeField]
        private float _pullRadius = 4f;

        [SerializeField]
        private float _pullSpeed = 12f;

        [SerializeField]
        private float _contactDistance = 0.6f;

        public Currency Currency => _currency;

        public GameObject Prefab => _prefab;

        public int Cap => _cap;

        public float Height => _height;

        public float PullRadius => _pullRadius;

        public float PullSpeed => _pullSpeed;

        public float ContactDistance => _contactDistance;
    }
}
