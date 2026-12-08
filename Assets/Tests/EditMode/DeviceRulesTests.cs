using ALS.Map;
using NUnit.Framework;
using UnityEngine;

namespace ALS.Tests.EditMode
{
    public class DeviceRulesTests
    {
        private static readonly Vector3[] _points =
        {
            new Vector3(9f, 0f, 0f),
            new Vector3(3f, 0f, 0f),
            new Vector3(30f, 0f, 0f),
        };

        [Test]
        public void NearestIndexPicksTheClosestPointInRange()
        {
            Assert.AreEqual(1, DeviceRules.NearestIndex(Vector3.zero, _points, 14f));
        }

        [Test]
        public void NearestIndexIsNegativeWhenNothingIsInRange()
        {
            Assert.AreEqual(-1, DeviceRules.NearestIndex(Vector3.zero, _points, 2f));
        }

        [Test]
        public void PowerSwitchPowersOnTheLastRequiredHit()
        {
            var power = new PowerSwitch(3);
            Assert.IsFalse(power.Hit());
            Assert.IsFalse(power.Hit());
            Assert.IsTrue(power.Hit());
            Assert.IsTrue(power.IsPowered);
        }

        [Test]
        public void PowerSwitchReportsThePowerOnlyOnce()
        {
            var power = new PowerSwitch(1);
            power.Hit();
            Assert.IsFalse(power.Hit());
        }

        [Test]
        public void TurretClockIsOfflineUntilStarted()
        {
            var clock = new TurretClock(45f, 0.25f);
            Assert.IsFalse(clock.IsOnline);
            Assert.AreEqual(0, clock.Tick(1f));
        }

        [Test]
        public void TurretClockFiresFourShotsPerSecond()
        {
            var clock = new TurretClock(45f, 0.25f);
            clock.Start();
            Assert.AreEqual(4, clock.Tick(1f));
        }

        [Test]
        public void TurretClockGoesOfflineAfterItsDuration()
        {
            var clock = new TurretClock(2f, 0.5f);
            clock.Start();
            Assert.AreEqual(4, clock.Tick(10f));
            Assert.IsFalse(clock.IsOnline);
        }

        [Test]
        public void TurretClockCanBeRestartedAfterExpiry()
        {
            var clock = new TurretClock(1f, 0.5f);
            clock.Start();
            clock.Tick(2f);
            clock.Start();
            Assert.IsTrue(clock.IsOnline);
        }
    }
}
