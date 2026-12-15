using System;
using ALS.Core;
using Unity.Collections;
using Unity.Netcode;
using UnityEngine;

namespace ALS.Net
{
    public class NetTeamRelay : MonoBehaviour
    {
        public const int NoUpgrade = byte.MaxValue;

        private const string XpMessage = "als.xp";
        private const string OfferMessage = "als.offer";
        private const string PickMessage = "als.pick";
        private const string UpgradeMessage = "als.upgrade";
        private const int MaxOffered = 8;
        private const byte NoWeapon = byte.MaxValue;

        private readonly int[] _offered = new int[MaxOffered];
        private NetworkManager _manager;
        private float _progress;
        private int _level;

        public event Action<float, int> XpReceived;

        public event Action<ulong, int[], int, WeaponOffer> OfferReceived;

        public event Action<int> UpgradeApplied;

        public event Action<ulong, int> PickReceived;

        public event Action<ulong> ClientConnected;

        public void BindServer(NetworkManager manager)
        {
            _manager = manager;
            manager.OnClientConnectedCallback += OnClientConnected;
            manager.CustomMessagingManager.RegisterNamedMessageHandler(PickMessage, OnPick);
        }

        public void BindClient(NetworkManager manager)
        {
            _manager = manager;
            manager.CustomMessagingManager.RegisterNamedMessageHandler(XpMessage, OnXp);
            manager.CustomMessagingManager.RegisterNamedMessageHandler(OfferMessage, OnOffer);
            manager.CustomMessagingManager.RegisterNamedMessageHandler(UpgradeMessage, OnUpgrade);
        }

        public void PublishXp(float progress, int level)
        {
            _progress = progress;
            _level = level;
            using var writer = new FastBufferWriter(sizeof(float) + sizeof(int), Allocator.Temp);
            WriteXp(writer);
            Broadcast(XpMessage, writer);
        }

        public void PublishOffer(ulong pickerId, int[] upgradeIndices, int count, WeaponOffer weapon)
        {
            const int offerBytes = sizeof(ulong) + sizeof(byte) + MaxOffered + sizeof(byte) + sizeof(byte);
            using var writer = new FastBufferWriter(offerBytes, Allocator.Temp);
            writer.WriteValueSafe(pickerId);
            writer.WriteValueSafe((byte)count);
            for (var index = 0; index < count; index++)
            {
                writer.WriteValueSafe((byte)upgradeIndices[index]);
            }

            writer.WriteValueSafe(weapon.IsOffered ? (byte)weapon.CatalogIndex : NoWeapon);
            writer.WriteValueSafe((byte)weapon.Rarity);
            Broadcast(OfferMessage, writer);
        }

        public void PublishUpgrade(int upgradeIndex)
        {
            using var writer = new FastBufferWriter(sizeof(byte), Allocator.Temp);
            writer.WriteValueSafe((byte)upgradeIndex);
            Broadcast(UpgradeMessage, writer);
        }

        public void SendUpgradeTo(ulong clientId, int upgradeIndex)
        {
            using var writer = new FastBufferWriter(sizeof(byte), Allocator.Temp);
            writer.WriteValueSafe((byte)upgradeIndex);
            _manager.CustomMessagingManager.SendNamedMessage(
                UpgradeMessage,
                clientId,
                writer,
                NetworkDelivery.ReliableSequenced
            );
        }

        public void SendPick(int cardIndex)
        {
            using var writer = new FastBufferWriter(sizeof(byte), Allocator.Temp);
            writer.WriteValueSafe((byte)cardIndex);
            _manager.CustomMessagingManager.SendNamedMessage(
                PickMessage,
                NetworkManager.ServerClientId,
                writer,
                NetworkDelivery.ReliableSequenced
            );
        }

        private void OnDestroy()
        {
            if (_manager != null)
            {
                _manager.OnClientConnectedCallback -= OnClientConnected;
            }
        }

        private void OnClientConnected(ulong clientId)
        {
            SendXpTo(clientId);
            ClientConnected?.Invoke(clientId);
        }

        private void WriteXp(FastBufferWriter writer)
        {
            writer.WriteValueSafe(_progress);
            writer.WriteValueSafe(_level);
        }

        private void SendXpTo(ulong clientId)
        {
            if (_level <= 0)
            {
                return;
            }

            using var writer = new FastBufferWriter(sizeof(float) + sizeof(int), Allocator.Temp);
            WriteXp(writer);
            _manager.CustomMessagingManager.SendNamedMessage(
                XpMessage,
                clientId,
                writer,
                NetworkDelivery.ReliableSequenced
            );
        }

        private void Broadcast(string messageName, FastBufferWriter writer)
        {
            if (_manager.ConnectedClientsIds.Count > 0)
            {
                _manager.CustomMessagingManager.SendNamedMessageToAll(
                    messageName,
                    writer,
                    NetworkDelivery.ReliableSequenced
                );
            }
        }

        private void OnXp(ulong senderId, FastBufferReader reader)
        {
            reader.ReadValueSafe(out float progress);
            reader.ReadValueSafe(out int level);
            XpReceived?.Invoke(progress, level);
        }

        private void OnOffer(ulong senderId, FastBufferReader reader)
        {
            reader.ReadValueSafe(out ulong pickerId);
            reader.ReadValueSafe(out byte count);
            var offered = Math.Min((int)count, MaxOffered);
            for (var index = 0; index < offered; index++)
            {
                reader.ReadValueSafe(out byte upgradeIndex);
                _offered[index] = upgradeIndex;
            }

            reader.ReadValueSafe(out byte weaponIndex);
            reader.ReadValueSafe(out byte rarity);
            var weapon = weaponIndex == NoWeapon ? WeaponOffer.None : new WeaponOffer(weaponIndex, rarity);
            OfferReceived?.Invoke(pickerId, _offered, offered, weapon);
        }

        private void OnUpgrade(ulong senderId, FastBufferReader reader)
        {
            reader.ReadValueSafe(out byte upgradeIndex);
            UpgradeApplied?.Invoke(upgradeIndex);
        }

        private void OnPick(ulong senderId, FastBufferReader reader)
        {
            reader.ReadValueSafe(out byte cardIndex);
            PickReceived?.Invoke(senderId, cardIndex);
        }
    }
}
