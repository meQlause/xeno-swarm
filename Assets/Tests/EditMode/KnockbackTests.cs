using ALS.Player;
using NUnit.Framework;
using UnityEngine;

namespace ALS.Tests.EditMode
{
    public class KnockbackTests
    {
        [Test]
        public void TravelsTheConfiguredDistanceAlongTheHit()
        {
            var knockback = new Knockback(0.3f, 12f);
            knockback.Hit(new Vector3(0f, 0f, 2f));
            var total = Vector3.zero;
            for (var index = 0; index < 600; index++)
            {
                total += knockback.Step(1f / 60f);
            }

            Assert.AreEqual(0.3f, total.z, 0.005f);
            Assert.AreEqual(0f, total.x, 0.0001f);
        }

        [Test]
        public void StartsAtDistanceTimesDecayAndFades()
        {
            var knockback = new Knockback(0.3f, 12f);
            knockback.Hit(Vector3.right);
            var first = knockback.Step(0.001f).x / 0.001f;
            Assert.AreEqual(3.6f, first, 0.05f);
            for (var index = 0; index < 100; index++)
            {
                knockback.Step(0.05f);
            }

            Assert.Less(knockback.Step(0.01f).magnitude, 0.0001f);
        }
    }
}
