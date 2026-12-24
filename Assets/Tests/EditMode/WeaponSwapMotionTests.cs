using ALS.UI;
using NUnit.Framework;

namespace ALS.Tests.EditMode
{
    public class WeaponSwapMotionTests
    {
        private const float Tolerance = 0.001f;

        [Test]
        public void RestsUntilTheFirstSwap()
        {
            var motion = new WeaponSwapMotion();
            Assert.IsFalse(motion.IsRunning);
            Assert.IsFalse(motion.IsCalloutShown);
            Assert.AreEqual(0f, motion.Press, Tolerance);
            Assert.AreEqual(0f, motion.Arrival, Tolerance);
        }

        [Test]
        public void FliesLandsHoldsAndDocks()
        {
            var motion = Started(WeaponChangeKind.Swapped);
            Assert.AreEqual(0f, motion.Flight, Tolerance);
            Assert.AreEqual(1f, motion.Press, Tolerance);
            Step(motion, 0.34f);
            Assert.AreEqual(1f, motion.Flight, Tolerance);
            Step(motion, 1f);
            Assert.AreEqual(0f, motion.Dock, Tolerance);
            Step(motion, 0.41f);
            Assert.Greater(motion.Dock, 0.9f);
            Assert.IsTrue(motion.IsCalloutShown);
            Step(motion, 0.02f);
            Assert.IsFalse(motion.IsCalloutShown);
            Assert.Greater(motion.Arrival, 0.5f);
            Step(motion, 2f);
            Assert.IsFalse(motion.IsRunning);
            Assert.AreEqual(0f, motion.Arrival, Tolerance);
        }

        [Test]
        public void HidesWhilePausedAndGoesOnAfterwards()
        {
            var motion = Started(WeaponChangeKind.Swapped);
            Step(motion, 0.5f);
            motion.Step(0f, 5f);
            Assert.IsFalse(motion.IsCalloutShown);
            Assert.AreEqual(0.5f, motion.Age, Tolerance);
            Step(motion, 0.01f);
            Assert.IsTrue(motion.IsCalloutShown);
        }

        [Test]
        public void StaysThroughTheShortFreezeOfAHit()
        {
            var motion = Started(WeaponChangeKind.Swapped);
            motion.Step(0f, 0.12f);
            Assert.IsTrue(motion.IsCalloutShown);
        }

        [TestCase(WeaponChangeKind.Swapped, true)]
        [TestCase(WeaponChangeKind.ReloadStopped, true)]
        [TestCase(WeaponChangeKind.OutOfAmmo, true)]
        [TestCase(WeaponChangeKind.NewWeapon, false)]
        public void OldWeaponHopsToTheButtonUnlessANewOneIsPickedUp(WeaponChangeKind kind, bool expected)
        {
            Assert.AreEqual(expected, Started(kind).IsHopping);
        }

        [Test]
        public void FinishStopsEverythingAtOnce()
        {
            var motion = Started(WeaponChangeKind.NewWeapon);
            motion.Finish();
            Assert.IsFalse(motion.IsRunning);
            Assert.IsFalse(motion.IsCalloutShown);
            Assert.GreaterOrEqual(motion.SinceDocked, 0f);
        }

        [Test]
        public void OvershootPassesTheTargetAndReturns()
        {
            Assert.AreEqual(0f, SwapEase.Overshoot(0f, 2f), Tolerance);
            Assert.Greater(SwapEase.Overshoot(0.7f, 2f), 1f);
            Assert.AreEqual(1f, SwapEase.Overshoot(1f, 2f), Tolerance);
        }

        private static WeaponSwapMotion Started(WeaponChangeKind kind)
        {
            var motion = new WeaponSwapMotion();
            motion.Show(kind);
            return motion;
        }

        private static void Step(WeaponSwapMotion motion, float seconds) => motion.Step(seconds, seconds);
    }
}
