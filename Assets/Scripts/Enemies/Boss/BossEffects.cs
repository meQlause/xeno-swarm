using ALS.Core;

namespace ALS.Enemies
{
    public class BossEffects
    {
        public BossEffects(EffectPool death, EffectPool gibs)
        {
            Death = death;
            Gibs = gibs;
        }

        public EffectPool Death { get; }

        public EffectPool Gibs { get; }

        public void Recycle()
        {
            Death.Recycle();
            Gibs.Recycle();
        }
    }
}
