using ALS.Core;
using NUnit.Framework;

namespace ALS.Tests.EditMode
{
    public class GhostFrameTests
    {
        [Test]
        public void NextIdCountsUpFromZeroToOne()
        {
            Assert.AreEqual(1, GhostFrame.NextId(0));
            Assert.AreEqual(8, GhostFrame.NextId(7));
        }

        [Test]
        public void NextIdWrapsToOneAndNeverReturnsZero()
        {
            Assert.AreEqual(1, GhostFrame.NextId(GhostFrame.MaxId));
        }
    }
}
