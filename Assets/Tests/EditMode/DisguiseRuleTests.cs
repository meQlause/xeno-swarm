using ALS.Enemies;
using NUnit.Framework;

namespace ALS.Tests.EditMode
{
    public class DisguiseRuleTests
    {
        private readonly DisguiseRule _rule = new DisguiseRule(new MimicTuning());

        [SetUp]
        public void Restart() => _rule.Reset();

        [Test]
        public void StaysHiddenWhileThePlayerIsFar()
        {
            _rule.Tick(5f, 20f, false);
            Assert.AreEqual(DisguisePhase.Hidden, _rule.Phase);
        }

        [TestCase(9f, false)]
        [TestCase(20f, true)]
        public void TransformsWhenApproachedOrShot(float distance, bool isAlarmed)
        {
            _rule.Tick(0.1f, distance, isAlarmed);
            Assert.AreEqual(DisguisePhase.Transforming, _rule.Phase);
            _rule.Tick(1.1f, distance, false);
            Assert.AreEqual(DisguisePhase.Revealed, _rule.Phase);
        }

        [Test]
        public void LosesPatienceSoAWaveCanEnd()
        {
            _rule.Tick(12.1f, 40f, false);
            Assert.AreEqual(DisguisePhase.Transforming, _rule.Phase);
        }
    }
}
