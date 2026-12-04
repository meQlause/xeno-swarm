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

        public float ScrapDropChance => _scrapDropChance;

        public int ScrapDropMinimum => _scrapDropMinimum;

        public int ScrapDropMaximum => _scrapDropMaximum;

        public int BossEmberDrop => _bossEmberDrop;
    }
}
