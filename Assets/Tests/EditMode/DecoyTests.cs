using ALS.Core;
using NUnit.Framework;
using UnityEngine;

namespace ALS.Tests.EditMode
{
    public class DecoyTests
    {
        private Decoy _decoy;
        private int _pulses;
        private int _explosions;
        private Vector3 _explodedAt;

        [SetUp]
        public void CreateDecoy()
        {
            _decoy = new Decoy(0.5f);
            _pulses = 0;
            _explosions = 0;
            _decoy.Pulsed += _ => _pulses++;
            _decoy.Exploded += point =>
            {
                _explosions++;
                _explodedAt = point;
            };
        }

        [Test]
        public void PlacingPulsesAtOnceAndActivates()
        {
            _decoy.Place(new Vector3(1f, 0f, 2f), 3f);
            Assert.IsTrue(_decoy.IsActive);
            Assert.AreEqual(1, _pulses);
            Assert.AreEqual(new Vector3(1f, 0f, 2f), _decoy.Position);
        }

        [Test]
        public void PulsesEveryInterval()
        {
            _decoy.Place(Vector3.zero, 3f);
            _decoy.Tick(0.5f);
            _decoy.Tick(0.5f);
            Assert.AreEqual(3, _pulses);
        }

        [Test]
        public void ExplodesOnceAtTheEndAndStops()
        {
            _decoy.Place(Vector3.one, 1f);
            _decoy.Tick(1.1f);
            Assert.AreEqual(1, _explosions);
            Assert.AreEqual(Vector3.one, _explodedAt);
            Assert.IsFalse(_decoy.IsActive);
            _decoy.Tick(5f);
            Assert.AreEqual(1, _explosions);
        }

        [Test]
        public void IdleDecoyDoesNothing()
        {
            _decoy.Tick(5f);
            Assert.AreEqual(0, _pulses);
            Assert.AreEqual(0, _explosions);
        }
    }
}
