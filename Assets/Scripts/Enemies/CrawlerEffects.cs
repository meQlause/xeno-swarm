using ALS.Core;

namespace ALS.Enemies
{
    public readonly struct CrawlerEffects
    {
        public CrawlerEffects(EffectPool death, EffectPool gibs)
        {
            Death = death;
            Gibs = gibs;
        }

        public EffectPool Death { get; }

        public EffectPool Gibs { get; }
    }
}
