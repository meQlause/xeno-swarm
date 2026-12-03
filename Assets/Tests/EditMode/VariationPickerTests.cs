using ALS.Audio;
using ALS.Core;
using NUnit.Framework;

namespace ALS.Tests.EditMode
{
    public class VariationPickerTests
    {
        [Test]
        public void SingleVariationAlwaysReturnsZero()
        {
            var picker = new VariationPicker(new SequenceRandom(0.9f), 1);
            Assert.AreEqual(0, picker.Pick(0, 1));
            Assert.AreEqual(0, picker.Pick(0, 1));
        }

        [Test]
        public void FirstPickUsesFullRange()
        {
            var picker = new VariationPicker(new SequenceRandom(0.99f), 1);
            Assert.AreEqual(3, picker.Pick(0, 4));
        }

        [Test]
        public void NeverRepeatsTheSameIndexInARow()
        {
            var picker = new VariationPicker(new SequenceRandom(0f, 0f, 0.5f, 0.99f, 0.34f), 1);
            var previous = -1;
            for (var round = 0; round < 5; round++)
            {
                var index = picker.Pick(0, 3);
                Assert.AreNotEqual(previous, index);
                previous = index;
            }
        }

        [Test]
        public void SoundsTrackTheirOwnLastIndex()
        {
            var picker = new VariationPicker(new SequenceRandom(0f), 2);
            Assert.AreEqual(0, picker.Pick(0, 3));
            Assert.AreEqual(0, picker.Pick(1, 3));
            Assert.AreEqual(1, picker.Pick(0, 3));
        }

        [Test]
        public void ShrinkingCountStillStaysInRange()
        {
            var picker = new VariationPicker(new SequenceRandom(0.99f), 1);
            picker.Pick(0, 5);
            Assert.AreEqual(1, picker.Pick(0, 2));
        }

        private sealed class SequenceRandom : IRandomSource
        {
            private readonly float[] _values;
            private int _position;

            public SequenceRandom(params float[] values)
            {
                _values = values;
            }

            public float NextValue()
            {
                return _values[_position++ % _values.Length];
            }
        }
    }
}
