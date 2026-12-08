using System.Collections.Generic;
using ALS.Map;
using NUnit.Framework;
using UnityEngine;

namespace ALS.Tests.EditMode
{
    public class HazardChainTests
    {
        private static readonly Vector3[] _line =
        {
            new Vector3(8f, 0f, 0f),
            new Vector3(2f, 0f, 0f),
            new Vector3(4f, 0f, 0f),
            new Vector3(30f, 0f, 0f),
        };

        [Test]
        public void ChainHopsToTheNearestFirst()
        {
            var order = new List<int>();
            HazardRules.ChainTargets(Vector3.zero, _line, new ChainSpec(3, 5f), order);
            CollectionAssert.AreEqual(new[] { 1, 2, 0 }, order);
        }

        [Test]
        public void ChainStopsAtTheMaximumTargets()
        {
            var order = new List<int>();
            HazardRules.ChainTargets(Vector3.zero, _line, new ChainSpec(2, 5f), order);
            Assert.AreEqual(2, order.Count);
        }

        [Test]
        public void ChainSkipsTargetsOutOfHopRange()
        {
            var order = new List<int>();
            HazardRules.ChainTargets(Vector3.zero, _line, new ChainSpec(4, 5f), order);
            CollectionAssert.DoesNotContain(order, 3);
        }

        [Test]
        public void ChainWithNoCandidatesIsEmpty()
        {
            var order = new List<int> { 9 };
            HazardRules.ChainTargets(Vector3.zero, new Vector3[0], new ChainSpec(3, 5f), order);
            Assert.AreEqual(0, order.Count);
        }

        [Test]
        public void TimedZoneExpiresAfterItsSeconds()
        {
            var timer = new ZoneTimer(6f);
            timer.Tick(5f);
            Assert.IsTrue(timer.IsActive);
            timer.Tick(1.5f);
            Assert.IsFalse(timer.IsActive);
        }

        [Test]
        public void ZeroSecondZoneNeverExpires()
        {
            var timer = new ZoneTimer(0f);
            timer.Tick(1000f);
            Assert.IsTrue(timer.IsActive);
        }

        [Test]
        public void TickerReportsWholeIntervalsAndKeepsRemainder()
        {
            var ticker = new DamageTicker(0.5f);
            Assert.AreEqual(0, ticker.Advance(0.4f));
            Assert.AreEqual(2, ticker.Advance(0.7f));
            Assert.AreEqual(0, ticker.Advance(0.05f));
            Assert.AreEqual(1, ticker.Advance(0.4f));
        }

        [Test]
        public void TickerWithoutIntervalNeverFires()
        {
            Assert.AreEqual(0, new DamageTicker(0f).Advance(5f));
        }
    }
}
