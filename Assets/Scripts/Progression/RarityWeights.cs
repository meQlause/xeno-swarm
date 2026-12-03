using ALS.Core;

namespace ALS.Progression
{
    public readonly struct RarityWeights
    {
        private readonly float _common;
        private readonly float _rare;
        private readonly float _epic;
        private readonly float _legendary;

        public RarityWeights(float common, float rare, float epic, float legendary)
        {
            _common = common;
            _rare = rare;
            _epic = epic;
            _legendary = legendary;
        }

        public float Total => _common + _rare + _epic + _legendary;

        public float WeightOf(Rarity rarity)
        {
            switch (rarity)
            {
                case Rarity.Common:
                    return _common;
                case Rarity.Rare:
                    return _rare;
                case Rarity.Epic:
                    return _epic;
                default:
                    return _legendary;
            }
        }
    }
}
