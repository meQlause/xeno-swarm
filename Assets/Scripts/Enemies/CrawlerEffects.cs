using ALS.Core;
using UnityEngine;

namespace ALS.Enemies
{
    public readonly struct CrawlerEffects
    {
        private CrawlerEffects(EffectPool death, EffectPool gibs)
        {
            Death = death;
            Gibs = gibs;
        }

        public EffectPool Death { get; }

        public EffectPool Gibs { get; }

        public static CrawlerEffects Create(ParticleSystem death, ParticleSystem gibs, int size, ISpawner spawner)
        {
            return new CrawlerEffects(new EffectPool(death, size, spawner), new EffectPool(gibs, size, spawner));
        }

        public void Recycle()
        {
            Death.Recycle();
            Gibs.Recycle();
        }
    }
}
