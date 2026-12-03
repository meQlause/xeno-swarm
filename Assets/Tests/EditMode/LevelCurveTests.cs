using ALS.Progression;
using NUnit.Framework;

namespace ALS.Tests.EditMode
{
    public class LevelCurveTests
    {
        [TestCase(1, 5)]
        [TestCase(2, 12)]
        [TestCase(3, 21)]
        [TestCase(4, 30)]
        [TestCase(5, 41)]
        [TestCase(6, 51)]
        [TestCase(10, 100)]
        public void XpForNextLevelFollowsPowerCurve(int level, int expected)
        {
            var curve = new LevelCurve(new LevelCurveSettings(5f, 1.3f));
            Assert.AreEqual(expected, curve.XpForNextLevel(level));
        }

        [Test]
        public void SettingsChangeTheCurve()
        {
            var curve = new LevelCurve(new LevelCurveSettings(10f, 1f));
            Assert.AreEqual(30, curve.XpForNextLevel(3));
        }
    }
}
