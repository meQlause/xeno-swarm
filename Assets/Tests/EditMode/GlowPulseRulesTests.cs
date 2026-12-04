using ALS.Map;
using NUnit.Framework;

namespace ALS.Tests.EditMode
{
    public class GlowPulseRulesTests
    {
        [Test]
        public void ScaleStaysBetweenOneMinusDepthAndOnePlusDepth()
        {
            for (var time = 0f; time < 10f; time += 0.1f)
            {
                var scale = GlowPulseRules.Scale(time, 2f, 0.4f);
                Assert.GreaterOrEqual(scale, 0.6f - 0.0001f);
                Assert.LessOrEqual(scale, 1.4f + 0.0001f);
            }
        }

        [Test]
        public void ScaleIsOneAtTimeZero()
        {
            Assert.AreEqual(1f, GlowPulseRules.Scale(0f, 3f, 0.5f), 0.0001f);
        }
    }
}
