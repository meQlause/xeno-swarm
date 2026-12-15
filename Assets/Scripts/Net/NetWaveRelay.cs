using System;
using Unity.Collections;
using Unity.Netcode;
using UnityEngine;

namespace ALS.Net
{
    public class NetWaveRelay : MonoBehaviour
    {
        private const string WaveMessage = "als.wave";
        private const string BossMessage = "als.boss";

        private NetworkManager _manager;
        private int _wave;
        private int _bossHealth;

        public event Action<int> WaveReceived;

        public event Action<int> BossHealthReceived;

        public void BindServer(NetworkManager manager)
        {
            _manager = manager;
            manager.OnClientConnectedCallback += SendCurrent;
        }

        public void BindClient(NetworkManager manager)
        {
            manager.CustomMessagingManager.RegisterNamedMessageHandler(WaveMessage, OnWave);
            manager.CustomMessagingManager.RegisterNamedMessageHandler(BossMessage, OnBossHealth);
        }

        public void PublishWave(int wave)
        {
            _wave = wave;
            Broadcast(WaveMessage, wave);
        }

        public void PublishBossHealth(int current)
        {
            _bossHealth = current;
            Broadcast(BossMessage, current);
        }

        private void OnDestroy()
        {
            if (_manager != null)
            {
                _manager.OnClientConnectedCallback -= SendCurrent;
            }
        }

        private void SendCurrent(ulong clientId)
        {
            SendTo(clientId, WaveMessage, _wave);
            SendTo(clientId, BossMessage, _bossHealth);
        }

        private void SendTo(ulong clientId, string messageName, int value)
        {
            if (value <= 0)
            {
                return;
            }

            using var writer = new FastBufferWriter(sizeof(int), Allocator.Temp);
            writer.WriteValueSafe(value);
            _manager.CustomMessagingManager.SendNamedMessage(
                messageName,
                clientId,
                writer,
                NetworkDelivery.ReliableSequenced
            );
        }

        private void Broadcast(string messageName, int value)
        {
            if (_manager.ConnectedClientsIds.Count == 0)
            {
                return;
            }

            using var writer = new FastBufferWriter(sizeof(int), Allocator.Temp);
            writer.WriteValueSafe(value);
            _manager.CustomMessagingManager.SendNamedMessageToAll(
                messageName,
                writer,
                NetworkDelivery.ReliableSequenced
            );
        }

        private void OnWave(ulong senderId, FastBufferReader reader)
        {
            reader.ReadValueSafe(out int wave);
            WaveReceived?.Invoke(wave);
        }

        private void OnBossHealth(ulong senderId, FastBufferReader reader)
        {
            reader.ReadValueSafe(out int current);
            BossHealthReceived?.Invoke(current);
        }
    }
}
