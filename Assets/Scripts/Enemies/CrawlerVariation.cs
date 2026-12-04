using ALS.Core;

namespace ALS.Enemies
{
    public readonly struct CrawlerVariation
    {
        private CrawlerVariation(float speed, float scale, float cycleOffset)
        {
            Speed = speed;
            Scale = scale;
            CycleOffset = cycleOffset;
        }

        public float Speed { get; }

        public float Scale { get; }

        public float CycleOffset { get; }

        public static CrawlerVariation Roll(IRandomSource random, CrawlerFeelData data)
        {
            var speed = 1f + (((random.NextValue() * 2f) - 1f) * data.SpeedVariation);
            var scale = 1f + (((random.NextValue() * 2f) - 1f) * data.ScaleVariation);
            return new CrawlerVariation(speed, scale, random.NextValue());
        }
    }
}
