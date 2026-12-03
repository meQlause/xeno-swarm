using ALS.Player;
using NUnit.Framework;

namespace ALS.Tests.EditMode
{
    public class RegenAccumulatorTests
    {
        [Test]
        public void NoRegenGivesNothing()
        {
            Assert.AreEqual(0, new RegenAccumulator().Step(10f, 0f));
        }

        [Test]
        public void SmallStepsAddUpToWholePoints()
        {
            var regen = new RegenAccumulator();
            var healed = 0;
            for (var frame = 0; frame < 8; frame++)
            {
                healed += regen.Step(0.25f, 1f);
            }

            Assert.AreEqual(2, healed);
        }

        [Test]
        public void BigStepPaysSeveralPoints()
        {
            Assert.AreEqual(3, new RegenAccumulator().Step(1.5f, 2f));
        }
    }
}
