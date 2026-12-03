using ALS.Map;
using NUnit.Framework;

namespace ALS.Tests.EditMode
{
    public class FuseTests
    {
        [Test]
        public void UnarmedFuseNeverFires()
        {
            var fuse = new Fuse(0.1f);
            Assert.IsFalse(fuse.Tick(5f));
        }

        [Test]
        public void ArmedFuseWaitsForDelay()
        {
            var fuse = new Fuse(0.1f);
            fuse.Arm();
            Assert.IsFalse(fuse.Tick(0.05f));
            Assert.IsTrue(fuse.Tick(0.06f));
        }

        [Test]
        public void FuseFiresOnlyOnce()
        {
            var fuse = new Fuse(0.1f);
            fuse.Arm();
            Assert.IsTrue(fuse.Tick(0.2f));
            Assert.IsFalse(fuse.Tick(0.2f));
        }

        [Test]
        public void ArmingTwiceDoesNotRestartCountdown()
        {
            var fuse = new Fuse(0.1f);
            fuse.Arm();
            fuse.Tick(0.08f);
            fuse.Arm();
            Assert.IsTrue(fuse.Tick(0.03f));
        }

        [Test]
        public void ArmingAfterFiringDoesNotFireAgain()
        {
            var fuse = new Fuse(0.1f);
            fuse.Arm();
            fuse.Tick(0.2f);
            fuse.Arm();
            Assert.IsFalse(fuse.Tick(0.2f));
        }
    }
}
