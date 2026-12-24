using UnityEngine;

namespace ALS.Progression
{
    [CreateAssetMenu(menuName = "ALS/Story Economy", fileName = "StoryEconomy")]
    public class StoryEconomyData : ScriptableObject
    {
        [SerializeField]
        [Range(0f, 1f)]
        private float _scrapDropChance = 0.25f;

        [SerializeField]
        [Min(1)]
        private int _scrapDropMinimum = 1;

        [SerializeField]
        [Min(1)]
        private int _scrapDropMaximum = 3;

        [SerializeField]
        [Min(0)]
        private int _bossEmberDrop = 12;

        [SerializeField]
        [Min(1)]
        private int _medkitMax = 2;

        [SerializeField]
        [Min(1)]
        private int _medkitPrice = 25;

        [SerializeField]
        [Range(0f, 1f)]
        private float _medkitHealFraction = 0.4f;

        [SerializeField]
        [Min(0f)]
        private float _medkitCooldownSeconds = 3f;

        [SerializeField]
        [Range(0f, 1f)]
        private float _checkpointHealFraction = 0.3f;

        [SerializeField]
        [Range(0f, 1f)]
        private float _respawnAmmoFraction = 0.5f;

        public float ScrapDropChance => _scrapDropChance;

        public int ScrapDropMinimum => _scrapDropMinimum;

        public int ScrapDropMaximum => _scrapDropMaximum;

        public int BossEmberDrop => _bossEmberDrop;

        public int MedkitMax => _medkitMax;

        public int MedkitPrice => _medkitPrice;

        public float MedkitHealFraction => _medkitHealFraction;

        public float MedkitCooldownSeconds => _medkitCooldownSeconds;

        public float CheckpointHealFraction => _checkpointHealFraction;

        public float RespawnAmmoFraction => _respawnAmmoFraction;
    }
}
