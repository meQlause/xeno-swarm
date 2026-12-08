using ALS.Audio;
using ALS.Map;

namespace ALS.Game
{
    public static class BreakSounds
    {
        public static SoundId Hit(BreakKind kind)
        {
            switch (kind)
            {
                case BreakKind.Crate:
                case BreakKind.Trap:
                case BreakKind.Golden:
                    return SoundId.CrateHit;
                case BreakKind.Container:
                case BreakKind.Lock:
                    return SoundId.BarrelHit;
                default:
                    return SoundId.CrawlerHit;
            }
        }

        public static SoundId Break(BreakKind kind)
        {
            switch (kind)
            {
                case BreakKind.Crate:
                case BreakKind.Trap:
                case BreakKind.Golden:
                    return SoundId.CrateBreak;
                case BreakKind.Container:
                    return SoundId.BarrelBreak;
                case BreakKind.Egg:
                case BreakKind.Lock:
                    return SoundId.CrystalShatter;
                default:
                    return SoundId.BarricadeBreak;
            }
        }
    }
}
