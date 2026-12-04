using ALS.Weapons;
using NUnit.Framework;

namespace ALS.Tests.EditMode
{
    public class HeatGaugeTests
    {
        private const float PerShot = 0.25f;
        private const float Delay = 0.5f;
        private const float CoolRate = 0.5f;
        private const float LockedSeconds = 2f;

        [Test]
        public void ShotAddsHeat()
        {
            var gauge = Create();
            gauge.AddShot();
            Assert.AreEqual(PerShot, gauge.Value, 0.0001f);
        }

        [Test]
        public void DoesNotCoolDuringDelay()
        {
            var gauge = Create();
            gauge.AddShot();
            gauge.Tick(Delay * 0.9f);
            Assert.AreEqual(PerShot, gauge.Value, 0.0001f);
        }

        [Test]
        public void CoolsAfterDelay()
        {
            var gauge = Create();
            gauge.AddShot();
            gauge.Tick(Delay);
            gauge.Tick(0.2f);
            Assert.AreEqual(PerShot - (CoolRate * 0.2f), gauge.Value, 0.0001f);
        }

        [Test]
        public void ShotRestartsDelay()
        {
            var gauge = Create();
            gauge.AddShot();
            gauge.Tick(Delay);
            gauge.AddShot();
            gauge.Tick(Delay * 0.9f);
            Assert.AreEqual(PerShot * 2f, gauge.Value, 0.0001f);
        }

        [Test]
        public void NeverGoesNegative()
        {
            var gauge = Create();
            gauge.AddShot();
            gauge.Tick(Delay);
            gauge.Tick(10f);
            Assert.AreEqual(0f, gauge.Value);
        }

        [Test]
        public void FullHeatLocksAndRaisesOverheated()
        {
            var gauge = Create();
            var raised = 0;
            gauge.Overheated += () => raised++;
            for (var shot = 0; shot < 4; shot++)
            {
                gauge.AddShot();
            }

            Assert.IsTrue(gauge.IsLocked);
            Assert.AreEqual(1f, gauge.Value, 0.0001f);
            Assert.AreEqual(1, raised);
        }

        [Test]
        public void LockedGaugeCoolsWithoutDelayAndUnlocksAtZero()
        {
            var gauge = Create();
            var cooled = 0;
            gauge.CooledDown += () => cooled++;
            for (var shot = 0; shot < 4; shot++)
            {
                gauge.AddShot();
            }

            gauge.Tick(LockedSeconds * 0.5f);
            Assert.IsTrue(gauge.IsLocked);
            Assert.AreEqual(0.5f, gauge.Value, 0.0001f);
            gauge.Tick(LockedSeconds * 0.5f);
            Assert.IsFalse(gauge.IsLocked);
            Assert.AreEqual(0f, gauge.Value);
            Assert.AreEqual(1, cooled);
        }

        [Test]
        public void HeatChangedReportsEveryChange()
        {
            var gauge = Create();
            var last = -1f;
            gauge.HeatChanged += value => last = value;
            gauge.AddShot();
            Assert.AreEqual(PerShot, last, 0.0001f);
            gauge.Tick(Delay);
            gauge.Tick(0.1f);
            Assert.AreEqual(PerShot - (CoolRate * 0.1f), last, 0.0001f);
        }

        [Test]
        public void IdleGaugeRaisesNothing()
        {
            var gauge = Create();
            var raised = 0;
            gauge.HeatChanged += _ => raised++;
            gauge.Tick(5f);
            Assert.AreEqual(0, raised);
        }

        [Test]
        public void HeatScaleReducesHeatPerShot()
        {
            var gauge = Create();
            gauge.SetHeatScale(0.5f);
            gauge.AddShot();
            Assert.AreEqual(PerShot * 0.5f, gauge.Value, 0.0001f);
        }

        private static HeatGauge Create()
        {
            return new HeatGauge(PerShot, Delay, CoolRate, LockedSeconds);
        }
    }
}
