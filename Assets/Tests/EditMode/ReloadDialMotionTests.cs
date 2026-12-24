using ALS.UI;
using NUnit.Framework;

namespace ALS.Tests.EditMode
{
    public class ReloadDialMotionTests
    {
        private const float Frame = 1f / 60f;
        private const float Tolerance = 0.001f;

        [Test]
        public void CountShowsTheTenthsStillToWait()
        {
            var motion = new ReloadDialMotion();
            motion.Run(0f, 1.5f);
            Assert.AreEqual(15, motion.TenthsLeft);
            motion.Run(0.5f, 0.75f);
            Assert.AreEqual(8, motion.TenthsLeft);
            Assert.AreEqual(0.5f, motion.Fill, Tolerance);
            motion.Run(0.99f, 0.01f);
            Assert.AreEqual(1, motion.TenthsLeft);
        }

        [Test]
        public void RunningDialPopsInAndSettles()
        {
            var motion = new ReloadDialMotion();
            motion.Run(0f, 2f);
            Assert.AreEqual(0f, motion.Alpha);
            Assert.Greater(motion.Scale, 1f);
            Advance(motion, 0.2f);
            motion.Run(0.1f, 1.8f);
            Assert.AreEqual(1f, motion.Alpha, Tolerance);
            Assert.AreEqual(1f, motion.Scale, Tolerance);
        }

        [Test]
        public void FinishedReloadShowsReadyThenHides()
        {
            var motion = new ReloadDialMotion();
            motion.Run(0.98f, 0.02f);
            motion.Finish();
            Assert.AreEqual(ReloadDialPhase.Ready, motion.Phase);
            Assert.AreEqual(1f, motion.Fill);
            Assert.AreEqual(0, motion.TenthsLeft);
            Assert.AreEqual(1f, motion.Alpha, Tolerance);
            Advance(motion, 0.6f);
            Assert.AreEqual(ReloadDialPhase.Hidden, motion.Phase);
            motion.Finish();
            Assert.AreEqual(ReloadDialPhase.Hidden, motion.Phase);
        }

        [Test]
        public void CancelledReloadLeavesFastWithoutReady()
        {
            var motion = new ReloadDialMotion();
            motion.Run(0.4f, 1f);
            Advance(motion, 0.2f);
            motion.Cancel();
            Assert.AreEqual(ReloadDialPhase.Cancelled, motion.Phase);
            Assert.AreEqual(10, motion.TenthsLeft);
            motion.Finish();
            Assert.AreEqual(ReloadDialPhase.Cancelled, motion.Phase);
            Advance(motion, 0.15f);
            Assert.AreEqual(ReloadDialPhase.Hidden, motion.Phase);
        }

        [Test]
        public void PauseHidesTheDialButHitstopDoesNot()
        {
            var motion = new ReloadDialMotion();
            motion.Run(0.4f, 1f);
            Advance(motion, 0.2f);
            motion.Step(0f, 0.12f);
            Assert.AreEqual(1f, motion.Alpha, Tolerance);
            motion.Step(0f, 0.12f);
            Assert.AreEqual(0f, motion.Alpha);
            motion.Step(Frame, Frame);
            Assert.AreEqual(ReloadDialPhase.Running, motion.Phase);
            Assert.AreEqual(1f, motion.Alpha, Tolerance);
        }

        private static void Advance(ReloadDialMotion motion, float seconds)
        {
            for (var elapsed = 0f; elapsed < seconds; elapsed += Frame)
            {
                motion.Step(Frame, Frame);
            }
        }
    }
}
