using UnityEngine;

namespace ALS.Progression
{
    [CreateAssetMenu(menuName = "ALS/Ammo Pickup", fileName = "AmmoPickup")]
    public class AmmoPickupData : ScriptableObject
    {
        [SerializeField]
        [Range(0f, 1f)]
        private float _ammoShare = 0.25f;

        [SerializeField]
        private float _pullRadius = 4f;

        [SerializeField]
        private float _pullSpeed = 12f;

        [SerializeField]
        private float _contactDistance = 0.6f;

        public float AmmoShare => _ammoShare;

        public float PullRadius => _pullRadius;

        public float PullSpeed => _pullSpeed;

        public float ContactDistance => _contactDistance;
    }
}
