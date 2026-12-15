using System;
using ALS.Core;
using Unity.Collections;
using Unity.Netcode;
using UnityEngine;

namespace ALS.Net
{
    public class NetHitRelay : MonoBehaviour
    {
        private const string HitMessage = "als.hit";
        private const int HitBytes = sizeof(ushort) + sizeof(ushort) + sizeof(byte);

        private NetworkManager _manager;

        public event Action<HitReport> HitReceived;

        public void BindServer(NetworkManager manager) => _manager = manager;

        public void BindClient(NetworkManager manager)
        {
            manager.CustomMessagingManager.RegisterNamedMessageHandler(HitMessage, OnHit);
        }

        public void Publish(HitReport report)
        {
            if (_manager.ConnectedClientsIds.Count == 0)
            {
                return;
            }

            using var writer = new FastBufferWriter(HitBytes, Allocator.Temp);
            writer.WriteValueSafe((ushort)report.TargetId);
            writer.WriteValueSafe((ushort)Math.Min(report.Amount, ushort.MaxValue));
            writer.WriteValueSafe(report.IsCrit);
            _manager.CustomMessagingManager.SendNamedMessageToAll(HitMessage, writer, NetworkDelivery.Unreliable);
        }

        private void OnHit(ulong senderId, FastBufferReader reader)
        {
            reader.ReadValueSafe(out ushort targetId);
            reader.ReadValueSafe(out ushort amount);
            reader.ReadValueSafe(out bool isCrit);
            HitReceived?.Invoke(new HitReport(targetId, amount, isCrit));
        }
    }
}
