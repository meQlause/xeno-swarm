using ALS.Core;
using UnityEngine;

namespace ALS.Progression
{
    [CreateAssetMenu(menuName = "ALS/Progression Data", fileName = "ProgressionData")]
    public class ProgressionData : ScriptableObject
    {
        [SerializeField]
        private float _baseXp = 5f;

        [SerializeField]
        private float _exponent = 1.3f;

        [SerializeField]
        private float _commonWeight = 60f;

        [SerializeField]
        private float _rareWeight = 28f;

        [SerializeField]
        private float _epicWeight = 10f;

        [SerializeField]
        private float _legendaryWeight = 2f;

        [SerializeField]
        private int _cardsPerLevel = 3;

        [SerializeField]
        [Min(0f)]
        private float _pickTimeoutSeconds = 12f;

        [SerializeField]
        private UpgradeData[] _upgrades;

        [SerializeField]
        private int _orbValue = 1;

        [SerializeField]
        private int _orbCap = 200;

        [SerializeField]
        private float _pickupRadius = 3f;

        [SerializeField]
        private float _pullSpeed = 15f;

        [SerializeField]
        private float _contactDistance = 0.5f;

        [SerializeField]
        private float _orbHeight = 0.5f;

        public int CardsPerLevel => _cardsPerLevel;

        public int OrbValue => _orbValue;

        public int OrbCap => _orbCap;

        public float PickupRadius => _pickupRadius;

        public float PullSpeed => _pullSpeed;

        public float ContactDistance => _contactDistance;

        public float OrbHeight => _orbHeight;

        public float PickTimeoutSeconds => _pickTimeoutSeconds;

        public UpgradeData[] Upgrades => _upgrades;

        public LevelCurveSettings ToCurve()
        {
            return new LevelCurveSettings(_baseXp, _exponent);
        }

        public RarityWeights ToWeights()
        {
            return new RarityWeights(_commonWeight, _rareWeight, _epicWeight, _legendaryWeight);
        }

        public UpgradeDefinition[] ToDefinitions()
        {
            var definitions = new UpgradeDefinition[_upgrades.Length];
            for (var index = 0; index < definitions.Length; index++)
            {
                definitions[index] = _upgrades[index].ToDefinition();
            }

            return definitions;
        }
    }
}
