using ALS.Enemies;
using NUnit.Framework;
using UnityEngine;

namespace ALS.Tests.EditMode
{
    public class BossWeakSpotTests
    {
        [Test]
        public void BreathingOpensTheCoreOnSchedule()
        {
            var spot = Create("{\"_openScale\":2,\"_breatheInterval\":12,\"_breatheSeconds\":3}");
            Assert.AreEqual(1f, spot.Scale(Vector3.forward, Vector3.forward));

            Run(spot, 12.2f);
            Assert.AreEqual(2f, spot.Scale(Vector3.forward, Vector3.forward));

            Run(spot, 3f);
            Assert.IsFalse(spot.IsOpen);
        }

        [Test]
        public void ArmorDeflectsTheFrontUntilItBreaks()
        {
            var spot = Create("{\"_hasArmor\":true,\"_armorBreaksAtPhase\":1}");
            var fromFront = spot.Scale(Vector3.forward, Vector3.back);
            var fromBehind = spot.Scale(Vector3.forward, Vector3.forward);
            Assert.Less(fromFront, 0.5f);
            Assert.Greater(fromBehind, 1f);

            spot.EnterPhase(1);

            Assert.AreEqual(1f, spot.Scale(Vector3.forward, Vector3.back));
        }

        [Test]
        public void OpenSpotIgnoresArmorAndKeepsTheLongerWindow()
        {
            var spot = Create("{\"_hasArmor\":true,\"_openScale\":2.5}");
            spot.Open(4f);
            spot.Open(1f);
            Run(spot, 2f);

            Assert.AreEqual(2.5f, spot.Scale(Vector3.forward, Vector3.back));
        }

        [Test]
        public void EachPhaseIsEnteredOnce()
        {
            var phases = new BossPhases(new[] { 0.65f, 0.3f });

            Assert.IsFalse(phases.TryAdvance(0.7f));
            Assert.IsTrue(phases.TryAdvance(0.6f));
            Assert.IsFalse(phases.TryAdvance(0.6f));
            Assert.IsTrue(phases.TryAdvance(0.1f));
            Assert.IsFalse(phases.TryAdvance(0.05f));
            Assert.AreEqual(2, phases.Index);
        }

        private static BossWeakSpot Create(string data)
        {
            return new BossWeakSpot(JsonUtility.FromJson<BossWeakSpotData>(data));
        }

        private static void Run(BossWeakSpot spot, float seconds)
        {
            for (var time = 0.05f; time < seconds; time += 0.1f)
            {
                spot.Tick(0.1f);
            }
        }
    }
}
