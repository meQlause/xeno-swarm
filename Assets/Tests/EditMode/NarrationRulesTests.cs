using ALS.Core;
using NUnit.Framework;

namespace ALS.Tests.EditMode
{
    public class NarrationRulesTests
    {
        private static readonly NarrationTiming _timing = new NarrationTiming(1.4f, 0.05f, 2.2f, 6.5f);

        [Test]
        public void ShortLinesStayReadable() =>
            Assert.AreEqual(2.2f, NarrationRules.LineSeconds("...", _timing), 0.001f);

        [Test]
        public void LongerLinesStayLongerUpToTheCap()
        {
            Assert.AreEqual(3.4f, NarrationRules.LineSeconds(new string('a', 40), _timing), 0.001f);
            Assert.AreEqual(6.5f, NarrationRules.LineSeconds(new string('a', 400), _timing), 0.001f);
        }

        [Test]
        public void FarFocusIsPulledWithinReach()
        {
            Assert.AreEqual(1f, NarrationRules.FocusScale(3f, 4f, 10f), 0.001f);
            Assert.AreEqual(0.5f, NarrationRules.FocusScale(60f, 80f, 50f), 0.001f);
        }
    }
}
