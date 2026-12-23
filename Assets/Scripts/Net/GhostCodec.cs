using ALS.Core;
using UnityEngine;

namespace ALS.Net
{
    public class GhostCodec
    {
        public const int EntryBytes = 8;
        private const int StateBits = 3;
        private const int StateMask = (1 << StateBits) - 1;
        private const int BossBit = 1 << StateBits;
        private const int VariantShift = StateBits + 1;
        private const int YawSteps = 256;
        private const float FullTurn = 360f;

        private readonly float _step;

        public GhostCodec(float positionStep)
        {
            _step = positionStep;
        }

        public static byte EncodeYaw(float degrees)
        {
            var turns = Mathf.Repeat(degrees, FullTurn) / FullTurn;
            return (byte)(Mathf.RoundToInt(turns * YawSteps) % YawSteps);
        }

        public static float DecodeYaw(byte value) => value * FullTurn / YawSteps;

        public static byte Pack(GhostTag tag)
        {
            var bossBit = tag.Kind == GhostKind.Boss ? BossBit : 0;
            return (byte)((tag.Variant << VariantShift) | bossBit | (int)tag.State);
        }

        public static GhostTag Unpack(byte flags)
        {
            var kind = (flags & BossBit) != 0 ? GhostKind.Boss : GhostKind.Crawler;
            return new GhostTag(kind, (GhostState)(flags & StateMask), flags >> VariantShift);
        }

        public short EncodeCoordinate(float value)
        {
            return (short)Mathf.Clamp(Mathf.RoundToInt(value / _step), short.MinValue, short.MaxValue);
        }

        public float DecodeCoordinate(short value) => value * _step;
    }
}
