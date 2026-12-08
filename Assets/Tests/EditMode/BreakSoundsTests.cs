using ALS.Audio;
using ALS.Game;
using ALS.Map;
using NUnit.Framework;

namespace ALS.Tests.EditMode
{
    public class BreakSoundsTests
    {
        [TestCase(BreakKind.Crate, SoundId.CrateHit)]
        [TestCase(BreakKind.Trap, SoundId.CrateHit)]
        [TestCase(BreakKind.Golden, SoundId.CrateHit)]
        [TestCase(BreakKind.Container, SoundId.BarrelHit)]
        [TestCase(BreakKind.Lock, SoundId.BarrelHit)]
        [TestCase(BreakKind.Egg, SoundId.CrawlerHit)]
        [TestCase(BreakKind.Nest, SoundId.CrawlerHit)]
        public void EveryKindHasItsOwnHitSound(BreakKind kind, SoundId expected)
        {
            Assert.AreEqual(expected, BreakSounds.Hit(kind));
        }

        [TestCase(BreakKind.Crate, SoundId.CrateBreak)]
        [TestCase(BreakKind.Container, SoundId.BarrelBreak)]
        [TestCase(BreakKind.Egg, SoundId.CrystalShatter)]
        [TestCase(BreakKind.Lock, SoundId.CrystalShatter)]
        [TestCase(BreakKind.Nest, SoundId.BarricadeBreak)]
        public void EveryKindHasItsOwnBreakSound(BreakKind kind, SoundId expected)
        {
            Assert.AreEqual(expected, BreakSounds.Break(kind));
        }
    }
}
