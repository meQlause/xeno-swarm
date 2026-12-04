using UnityEngine;

namespace ALS.Map
{
    [CreateAssetMenu(menuName = "ALS/Egg Sac", fileName = "EggSac")]
    public class EggData : ScriptableObject
    {
        [SerializeField]
        private float _triggerRadius = 9f;

        [SerializeField]
        private float _hatchSeconds = 4f;

        [SerializeField]
        [Min(1)]
        private int _crawlersMinimum = 2;

        [SerializeField]
        [Min(1)]
        private int _crawlersMaximum = 3;

        [SerializeField]
        private float _spawnRadius = 1.2f;

        [SerializeField]
        private float _pulseScale = 0.12f;

        [SerializeField]
        private float _pulseSpeed = 9f;

        public float TriggerRadius => _triggerRadius;

        public float HatchSeconds => _hatchSeconds;

        public int CrawlersMinimum => _crawlersMinimum;

        public int CrawlersMaximum => _crawlersMaximum;

        public float SpawnRadius => _spawnRadius;

        public float PulseScale => _pulseScale;

        public float PulseSpeed => _pulseSpeed;
    }
}
