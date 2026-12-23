using ALS.Core;
using ALS.Net;
using NUnit.Framework;

namespace ALS.Tests.EditMode
{
    public class GhostCodecTests
    {
        private const float Step = 0.05f;
        private readonly GhostCodec _codec = new GhostCodec(Step);

        [TestCase(0f)]
        [TestCase(12.34f)]
        [TestCase(-87.65f)]
        public void CoordinateRoundTripStaysWithinHalfAStep(float value)
        {
            var decoded = _codec.DecodeCoordinate(_codec.EncodeCoordinate(value));
            Assert.AreEqual(value, decoded, (Step / 2f) + 0.0001f);
        }

        [Test]
        public void CoordinateOutsideTheRangeIsClamped()
        {
            Assert.AreEqual(short.MaxValue, _codec.EncodeCoordinate(100000f));
            Assert.AreEqual(short.MinValue, _codec.EncodeCoordinate(-100000f));
        }

        [TestCase(0f)]
        [TestCase(90f)]
        [TestCase(179.5f)]
        [TestCase(-45f)]
        public void YawRoundTripStaysWithinOneStep(float degrees)
        {
            var decoded = GhostCodec.DecodeYaw(GhostCodec.EncodeYaw(degrees));
            var difference = UnityEngine.Mathf.DeltaAngle(degrees, decoded);
            Assert.LessOrEqual(UnityEngine.Mathf.Abs(difference), 360f / 256f);
        }

        [Test]
        public void YawJustBelowFullTurnWrapsToZero()
        {
            Assert.AreEqual(0, GhostCodec.EncodeYaw(359.9f));
        }

        [TestCase(GhostKind.Crawler, GhostState.Moving, 0)]
        [TestCase(GhostKind.Crawler, GhostState.Attacking, 7)]
        [TestCase(GhostKind.Crawler, GhostState.Dying, 3)]
        [TestCase(GhostKind.Boss, GhostState.Moving, 4)]
        [TestCase(GhostKind.Boss, GhostState.Dying, 15)]
        [TestCase(GhostKind.Crawler, GhostState.Striking, 7)]
        [TestCase(GhostKind.Crawler, GhostState.Telling, 2)]
        public void FlagsRoundTrip(GhostKind kind, GhostState state, int variant)
        {
            var tag = GhostCodec.Unpack(GhostCodec.Pack(new GhostTag(kind, state, variant)));
            Assert.AreEqual(kind, tag.Kind);
            Assert.AreEqual(state, tag.State);
            Assert.AreEqual(variant, tag.Variant);
        }

        [TestCase(0, 96, 0)]
        [TestCase(1, 96, 1)]
        [TestCase(96, 96, 1)]
        [TestCase(97, 96, 2)]
        [TestCase(151, 96, 2)]
        [TestCase(10, 0, 0)]
        public void PacketCountRoundsUp(int entries, int perPacket, int expected)
        {
            Assert.AreEqual(expected, SnapshotChunks.PacketCount(entries, perPacket));
        }

        [Test]
        public void EntriesPerPacketSumToTheTotal()
        {
            var total = 151;
            var perPacket = 64;
            var sum = 0;
            for (var index = 0; index < SnapshotChunks.PacketCount(total, perPacket); index++)
            {
                sum += SnapshotChunks.EntriesIn(index, total, perPacket);
            }

            Assert.AreEqual(total, sum);
        }
    }
}
