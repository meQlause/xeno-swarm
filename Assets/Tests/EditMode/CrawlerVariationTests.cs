using ALS.Core;
using ALS.Enemies;
using NUnit.Framework;
using UnityEngine;

namespace ALS.Tests.EditMode
{
    public class CrawlerVariationTests
    {
        [Test]
        public void RollMapsRandomValuesToSpeedScaleAndCycle()
        {
            var data = ScriptableObject.CreateInstance<CrawlerFeelData>();

            var low = CrawlerVariation.Roll(new FixedRandom(0f, 1f, 0.25f), data);
            var high = CrawlerVariation.Roll(new FixedRandom(1f, 0f, 0.75f), data);

            Assert.AreEqual(0.9f, low.Speed, 0.0001f);
            Assert.AreEqual(1.08f, low.Scale, 0.0001f);
            Assert.AreEqual(0.25f, low.CycleOffset);
            Assert.AreEqual(1.1f, high.Speed, 0.0001f);
            Assert.AreEqual(0.92f, high.Scale, 0.0001f);
            Object.DestroyImmediate(data);
        }

        private sealed class FixedRandom : IRandomSource
        {
            private readonly float[] _values;
            private int _next;

            public FixedRandom(params float[] values)
            {
                _values = values;
            }

            public float NextValue()
            {
                return _values[_next++];
            }
        }
    }
}
