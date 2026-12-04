using System.Collections.Generic;
using ALS.Weapons;
using NUnit.Framework;

namespace ALS.Tests.EditMode
{
    public class BurnLedgerTests
    {
        private readonly List<string> _ticks = new List<string>();

        [Test]
        public void BurnTicksOnItsIntervalUntilItExpires()
        {
            var ledger = new BurnLedger<string>(4, 0.5f);
            ledger.Ignite("crawler", 1.2f);
            for (var step = 0; step < 14; step++)
            {
                ledger.Tick(0.1f, Record);
            }

            Assert.AreEqual(2, _ticks.Count);
            Assert.AreEqual(0, ledger.Count);
        }

        [Test]
        public void IgnitingAgainRefreshesInsteadOfStacking()
        {
            var ledger = new BurnLedger<string>(4, 0.5f);
            ledger.Ignite("crawler", 1f);
            ledger.Tick(0.9f, Record);
            ledger.Ignite("crawler", 1f);
            Assert.AreEqual(1, ledger.Count);
            ledger.Tick(0.9f, Record);
            Assert.AreEqual(1, ledger.Count);
        }

        [Test]
        public void FullLedgerIgnoresNewTargetsAndDeadTargetsAreDropped()
        {
            var ledger = new BurnLedger<string>(1, 0.5f);
            ledger.Ignite("first", 5f);
            ledger.Ignite("second", 5f);
            Assert.AreEqual(1, ledger.Count);
            ledger.Tick(0.5f, _ => false);
            Assert.AreEqual(0, ledger.Count);
        }

        private bool Record(string target)
        {
            _ticks.Add(target);
            return true;
        }
    }
}
