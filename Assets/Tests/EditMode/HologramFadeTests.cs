using ALS.Core;
using NUnit.Framework;

namespace ALS.Tests.EditMode
{
    public class HologramFadeTests
    {
        [Test]
        public void FadesInThenHoldsThenFadesOut()
        {
            Assert.AreEqual(0f, HologramFade.Alpha(0f, 3f, 0.5f), 0.0001f);
            Assert.AreEqual(0.5f, HologramFade.Alpha(0.25f, 3f, 0.5f), 0.0001f);
            Assert.AreEqual(1f, HologramFade.Alpha(1.5f, 3f, 0.5f), 0.0001f);
            Assert.AreEqual(0.5f, HologramFade.Alpha(2.75f, 3f, 0.5f), 0.0001f);
        }

        [Test]
        public void IsInvisibleOutsideItsLifetime()
        {
            Assert.AreEqual(0f, HologramFade.Alpha(-1f, 3f, 0.5f));
            Assert.AreEqual(0f, HologramFade.Alpha(3f, 3f, 0.5f));
            Assert.AreEqual(0f, HologramFade.Alpha(9f, 3f, 0.5f));
        }

        [Test]
        public void SweepRisesFromZeroToOneAndHolds()
        {
            Assert.AreEqual(0f, HologramFade.Sweep(0f, 0.4f), 0.0001f);
            Assert.AreEqual(0.5f, HologramFade.Sweep(0.2f, 0.4f), 0.0001f);
            Assert.AreEqual(1f, HologramFade.Sweep(0.4f, 0.4f), 0.0001f);
            Assert.AreEqual(1f, HologramFade.Sweep(5f, 0.4f), 0.0001f);
            Assert.AreEqual(1f, HologramFade.Sweep(0.1f, 0f), 0.0001f);
        }

        [Test]
        public void ShortLifetimeNeverExceedsFullAlpha()
        {
            Assert.LessOrEqual(HologramFade.Alpha(0.2f, 0.4f, 0.5f), 1f);
            Assert.Greater(HologramFade.Alpha(0.2f, 0.4f, 0.5f), 0f);
        }
    }
}
