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
        private const string ArmMessage = "als.arm";
        private const string PodMessage = "als.pod";
        private const int ArmBytes = sizeof(byte) + sizeof(byte);
        private const int PodBytes = sizeof(bool) + sizeof(byte) + (sizeof(float) * 3);
        private const int ShotBytes = sizeof(byte) + (sizeof(float) * 4);
        private const int NoticeBytes = ShotBytes + sizeof(byte);

        private NetworkManager _manager;
        private PodNotice _lastPod;

        public event Action<ulong, ShotRequest> FireReceived;

        public event Action<ArmNotice> ArmReceived;

        public event Action<PodNotice> PodReceived;

        public event Action<ShotNotice> ShotReceived;

        public void BindServer(NetworkManager manager)
        {
            _manager = manager;
            manager.CustomMessagingManager.RegisterNamedMessageHandler(FireMessage, OnFire);
        }

        public void BindClient(NetworkManager manager)
        {
            _manager = manager;
            manager.CustomMessagingManager.RegisterNamedMessageHandler(ShotMessage, OnShot);
            manager.CustomMessagingManager.RegisterNamedMessageHandler(ArmMessage, OnArm);
            manager.CustomMessagingManager.RegisterNamedMessageHandler(PodMessage, OnPod);
        }

        public void SendArm(ulong clientId, ArmNotice notice)
        {
            using var writer = new FastBufferWriter(ArmBytes, Allocator.Temp);
            writer.WriteValueSafe((byte)notice.Kind);
            writer.WriteValueSafe((byte)notice.WeaponIndex);
            _manager.CustomMessagingManager.SendNamedMessage(
                ArmMessage,
                clientId,
                writer,
                NetworkDelivery.ReliableSequenced
            );
        }

        public void PublishPod(PodNotice notice)
        {
            _lastPod = notice;
            foreach (var clientId in _manager.ConnectedClientsIds)
            {
                SendPod(clientId, notice);
            }
        }

        public void SendPodTo(ulong clientId)
        {
            if (_lastPod.IsActive)
            {
                SendPod(clientId, _lastPod);
            }
        }

        public void SendFire(ShotRequest request)
        {
            using var writer = new FastBufferWriter(ShotBytes, Allocator.Temp);
            Write(writer, request);
            _manager.CustomMessagingManager.SendNamedMessage(
                FireMessage,
                NetworkManager.ServerClientId,
                writer,
                NetSlotRules.IsReliable(request.WeaponSlot)
                    ? NetworkDelivery.ReliableSequenced
                    : NetworkDelivery.UnreliableSequenced
            );
        }

        public void Relay(ulong shooterId, ShotNotice notice)
        {
            using var writer = new FastBufferWriter(NoticeBytes, Allocator.Temp);
            Write(writer, notice.Request);
            writer.WriteValueSafe((byte)notice.WeaponIndex);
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

        private void SendPod(ulong clientId, PodNotice notice)
        {
            using var writer = new FastBufferWriter(PodBytes, Allocator.Temp);
            writer.WriteValueSafe(notice.IsActive);
            writer.WriteValueSafe((byte)notice.WeaponIndex);
            writer.WriteValueSafe(notice.Position.x);
            writer.WriteValueSafe(notice.Position.y);
            writer.WriteValueSafe(notice.Position.z);
            _manager.CustomMessagingManager.SendNamedMessage(
                PodMessage,
                clientId,
                writer,
                NetworkDelivery.ReliableSequenced
            );
        }

        private void OnFire(ulong senderId, FastBufferReader reader)
        {
            FireReceived?.Invoke(senderId, Read(reader));
        }

        private void OnArm(ulong senderId, FastBufferReader reader)
        {
            reader.ReadValueSafe(out byte kind);
            reader.ReadValueSafe(out byte weaponIndex);
            ArmReceived?.Invoke(new ArmNotice((ArmKind)kind, weaponIndex));
        }

        private void OnPod(ulong senderId, FastBufferReader reader)
        {
            reader.ReadValueSafe(out bool isActive);
            reader.ReadValueSafe(out byte weaponIndex);
            reader.ReadValueSafe(out float posX);
            reader.ReadValueSafe(out float posY);
            reader.ReadValueSafe(out float posZ);
            PodReceived?.Invoke(new PodNotice(isActive, weaponIndex, new Vector3(posX, posY, posZ)));
        }

        private void OnShot(ulong senderId, FastBufferReader reader)
        {
            var request = Read(reader);
            reader.ReadValueSafe(out byte weaponIndex);
            ShotReceived?.Invoke(new ShotNotice(request, weaponIndex));
        }
    }
}
