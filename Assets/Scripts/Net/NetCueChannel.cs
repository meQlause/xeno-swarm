using System;
using ALS.Core;
using Unity.Collections;
using Unity.Netcode;
using UnityEngine;

namespace ALS.Net
{
    public class NetCueChannel
    {
        private const string CueMessage = "als.cue";
        private const int HeaderBytes = (sizeof(byte) * 3) + (sizeof(float) * 2);
        private const int AreaBytes = sizeof(byte) + (sizeof(float) * 6);
        private const int MaxAreas = 16;

        private NetworkManager _manager;

        public event Action<BossCue> CueReceived;

        public void BindServer(NetworkManager manager) => _manager = manager;

        public void BindClient(NetworkManager manager)
        {
            manager.CustomMessagingManager.RegisterNamedMessageHandler(CueMessage, OnCue);
        }

        public void Publish(BossCue cue)
        {
            if (_manager.ConnectedClientsIds.Count == 0)
            {
                return;
            }

            var count = Mathf.Min(cue.Areas.Count, MaxAreas);
            using var writer = new FastBufferWriter(HeaderBytes + (count * AreaBytes), Allocator.Temp);
            writer.WriteValueSafe((byte)cue.Kind);
            writer.WriteValueSafe((byte)cue.LookIndex);
            writer.WriteValueSafe(cue.Seconds);
            writer.WriteValueSafe(cue.Speed);
            writer.WriteValueSafe((byte)count);
            for (var index = 0; index < count; index++)
            {
                Write(writer, cue.Areas[index]);
            }

            _manager.CustomMessagingManager.SendNamedMessageToAll(
                CueMessage,
                writer,
                NetworkDelivery.ReliableSequenced
            );
        }

        private static void Write(FastBufferWriter writer, BossArea area)
        {
            writer.WriteValueSafe((byte)area.Shape);
            writer.WriteValueSafe(area.Origin.x);
            writer.WriteValueSafe(area.Origin.y);
            writer.WriteValueSafe(area.Origin.z);
            writer.WriteValueSafe(Mathf.Atan2(area.Heading.x, area.Heading.z) * Mathf.Rad2Deg);
            writer.WriteValueSafe(area.Width);
            writer.WriteValueSafe(area.Reach);
        }

        private static BossArea Read(FastBufferReader reader)
        {
            reader.ReadValueSafe(out byte shape);
            reader.ReadValueSafe(out float originX);
            reader.ReadValueSafe(out float originY);
            reader.ReadValueSafe(out float originZ);
            reader.ReadValueSafe(out float yaw);
            reader.ReadValueSafe(out float width);
            reader.ReadValueSafe(out float reach);
            var heading = Quaternion.Euler(0f, yaw, 0f) * Vector3.forward;
            return new BossArea(
                (BossShape)shape,
                new Vector3(originX, originY, originZ),
                heading,
                new Vector2(width, reach)
            );
        }

        private void OnCue(ulong senderId, FastBufferReader reader)
        {
            reader.ReadValueSafe(out byte kind);
            reader.ReadValueSafe(out byte lookIndex);
            reader.ReadValueSafe(out float seconds);
            reader.ReadValueSafe(out float speed);
            reader.ReadValueSafe(out byte count);
            var areas = new BossArea[Mathf.Min(count, MaxAreas)];
            for (var index = 0; index < areas.Length; index++)
            {
                areas[index] = Read(reader);
            }

            CueReceived?.Invoke(new BossCue((BossCueKind)kind, (lookIndex, seconds, speed), areas));
        }
    }
}
