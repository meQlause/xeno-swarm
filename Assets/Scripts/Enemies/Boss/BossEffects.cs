using ALS.Core;

namespace ALS.Enemies
{
    public class BossEffects
    {
        public BossEffects(EffectPool stomp, EffectPool death, EffectPool gibs, EffectPool acidHit)
        {
            Stomp = stomp;
            Death = death;
            Gibs = gibs;
            AcidHit = acidHit;
        }

        public EffectPool Stomp { get; }

        public EffectPool Death { get; }

        public EffectPool Gibs { get; }

        public EffectPool AcidHit { get; }

        public void Recycle()
        {
            Stomp.Recycle();
            Death.Recycle();
            Gibs.Recycle();
            AcidHit.Recycle();
        }
    }
}
