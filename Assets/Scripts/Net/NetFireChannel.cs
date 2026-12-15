using System;
using ALS.Core;
using Unity.Collections;
using Unity.Netcode;
using UnityEngine;

namespace ALS.Net
{
    public class NetFireChannel : MonoBehaviour
    {
        private const string FireMessage = "als.fire";
        private const string ShotMessage = "als.shot";
        private const int ShotBytes = sizeof(byte) + (sizeof(float) * 4);

        private NetworkManager _manager;

        public event Action<ulong, ShotRequest> FireReceived;

        public event Action<ShotRequest> ShotReceived;

        public void BindServer(NetworkManager manager)
        {
            _manager = manager;
            manager.CustomMessagingManager.RegisterNamedMessageHandler(FireMessage, OnFire);
        }

        public void BindClient(NetworkManager manager)
        {
            _manager = manager;
            manager.CustomMessagingManager.RegisterNamedMessageHandler(ShotMessage, OnShot);
        }

        public void SendFire(ShotRequest request)
        {
            using var writer = new FastBufferWriter(ShotBytes, Allocator.Temp);
            Write(writer, request);
            _manager.CustomMessagingManager.SendNamedMessage(
                FireMessage,
                NetworkManager.ServerClientId,
                writer,
                NetworkDelivery.UnreliableSequenced
            );
        }

        public void Relay(ulong shooterId, ShotRequest request)
        {
            using var writer = new FastBufferWriter(ShotBytes, Allocator.Temp);
            Write(writer, request);
            foreach (var clientId in _manager.ConnectedClientsIds)
            {
                if (clientId != shooterId)
                {
                    _manager.CustomMessagingManager.SendNamedMessage(
                        ShotMessage,
                        clientId,
                        writer,
                        NetworkDelivery.UnreliableSequenced
                    );
                }
            }
        }

        private static void Write(FastBufferWriter writer, ShotRequest request)
        {
            writer.WriteValueSafe((byte)request.WeaponSlot);
            writer.WriteValueSafe(request.Origin.x);
            writer.WriteValueSafe(request.Origin.y);
            writer.WriteValueSafe(request.Origin.z);
            writer.WriteValueSafe(request.YawDegrees);
        }

        private static ShotRequest Read(FastBufferReader reader)
        {
            reader.ReadValueSafe(out byte slot);
            reader.ReadValueSafe(out float originX);
            reader.ReadValueSafe(out float originY);
            reader.ReadValueSafe(out float originZ);
            reader.ReadValueSafe(out float yaw);
            return new ShotRequest(slot, new Vector3(originX, originY, originZ), yaw);
        }

        private void OnFire(ulong senderId, FastBufferReader reader)
        {
            FireReceived?.Invoke(senderId, Read(reader));
        }

        private void OnShot(ulong senderId, FastBufferReader reader)
        {
            ShotReceived?.Invoke(Read(reader));
        }
    }
}
