using UnityEngine;

namespace ALS.Progression
{
    [CreateAssetMenu(menuName = "ALS/Heal Pickup", fileName = "HealPickup")]
    public class HealPickupData : ScriptableObject
    {
        [SerializeField]
        private GameObject _prefab;

        [SerializeField]
        [Min(1)]
        private int _cap = 12;

        [SerializeField]
        private float _height = 0.5f;

        [SerializeField]
        [Range(0f, 1f)]
        private float _healFraction = 0.15f;

        [SerializeField]
        private float _pullRadius = 4f;

        [SerializeField]
        private float _pullSpeed = 12f;

        [SerializeField]
        private float _contactDistance = 0.6f;

        public GameObject Prefab => _prefab;

        public int Cap => _cap;

        public float Height => _height;

        public float HealFraction => _healFraction;

        public float PullRadius => _pullRadius;

        public float PullSpeed => _pullSpeed;

        public float ContactDistance => _contactDistance;
    }
}
