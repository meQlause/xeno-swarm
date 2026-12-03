using ALS.Progression;
using NUnit.Framework;

namespace ALS.Tests.EditMode
{
    public class OrbLedgerTests
    {
        [Test]
        public void AddUsesFreeSlotsInOrder()
        {
            var ledger = new OrbLedger(3);
            Assert.AreEqual(0, ledger.Add(1));
            Assert.AreEqual(1, ledger.Add(1));
            Assert.IsTrue(ledger.IsActive(1));
            Assert.IsFalse(ledger.IsActive(2));
        }

        [Test]
        public void FullLedgerMergesOldestIntoNewOrb()
        {
            var ledger = new OrbLedger(3);
            ledger.Add(1);
            ledger.Add(2);
            ledger.Add(3);
            var slot = ledger.Add(4);
            Assert.AreEqual(0, slot);
            Assert.AreEqual(5, ledger.Remove(slot));
        }

        [Test]
        public void MergeTargetsOldestEvenWhenAnEarlierSlotWasReused()
        {
            var ledger = new OrbLedger(3);
            ledger.Add(1);
            ledger.Add(1);
            ledger.Add(1);
            ledger.Remove(0);
            ledger.Add(1);
            var slot = ledger.Add(1);
            Assert.AreEqual(1, slot);
            Assert.AreEqual(2, ledger.Remove(slot));
        }

        [Test]
        public void RemoveReturnsValueAndFreesSlot()
        {
            var ledger = new OrbLedger(2);
            var slot = ledger.Add(7);
            Assert.AreEqual(7, ledger.Remove(slot));
            Assert.IsFalse(ledger.IsActive(slot));
            Assert.AreEqual(slot, ledger.Add(1));
        }

        [Test]
        public void TotalValueIsKeptWhenCapacityIsExceeded()
        {
            var ledger = new OrbLedger(5);
            for (var drop = 0; drop < 50; drop++)
            {
                ledger.Add(1);
            }

            var total = 0;
            for (var slot = 0; slot < ledger.Capacity; slot++)
            {
                total += ledger.Remove(slot);
            }

            Assert.AreEqual(50, total);
        }
    }
}
