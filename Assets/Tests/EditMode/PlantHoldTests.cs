using ALS.Player;
using NUnit.Framework;

namespace ALS.Tests.EditMode
{
    public class PlantHoldTests
    {
        private PlantHold _hold;

        [SetUp]
        public void CreateHold()
        {
            _hold = new PlantHold(0.5f);
        }

        [Test]
        public void PlantsAfterHoldingLongEnough()
        {
            _hold.Tick(0.3f, true, true);
            Assert.IsFalse(_hold.IsPlanted);
            _hold.Tick(0.3f, true, true);
            Assert.IsTrue(_hold.IsPlanted);
        }

        [Test]
        public void ReleasingUnplants()
        {
            _hold.Tick(1f, true, true);
            _hold.Tick(0.016f, false, true);
            Assert.IsFalse(_hold.IsPlanted);
        }

        [Test]
        public void CannotPlantWhileBlockedButPlantsWhenFree()
        {
            _hold.Tick(1f, true, false);
            Assert.IsFalse(_hold.IsPlanted);
            _hold.Tick(0.016f, true, true);
            Assert.IsTrue(_hold.IsPlanted);
        }

        [Test]
        public void StaysPlantedWhenBlockedAfterPlanting()
        {
            _hold.Tick(1f, true, true);
            _hold.Tick(0.1f, true, false);
            Assert.IsTrue(_hold.IsPlanted);
        }

        [Test]
        public void ShortTapNeverPlantsAndRestartsTheHold()
        {
            _hold.Tick(0.3f, true, true);
            _hold.Tick(0.016f, false, true);
            _hold.Tick(0.3f, true, true);
            Assert.IsFalse(_hold.IsPlanted);
        }
    }
}
