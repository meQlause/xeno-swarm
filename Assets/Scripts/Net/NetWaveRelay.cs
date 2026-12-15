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
        private const string OverMessage = "als.over";
        private const string RestartMessage = "als.restart";
        private const string BarrelMessage = "als.barrel";

        private NetworkManager _manager;
        private int _wave;
        private int _bossHealth;

        public event Action<int> WaveReceived;

        public event Action<int> BossHealthReceived;

        public event Action<int, int, float> GameOverReceived;

        public event Action RestartReceived;

        public event Action<int> BarrelReceived;

        public void BindServer(NetworkManager manager)
        {
            _manager = manager;
            manager.OnClientConnectedCallback += SendCurrent;
        }

        public void BindClient(NetworkManager manager)
        {
            manager.CustomMessagingManager.RegisterNamedMessageHandler(WaveMessage, OnWave);
            manager.CustomMessagingManager.RegisterNamedMessageHandler(BossMessage, OnBossHealth);
            manager.CustomMessagingManager.RegisterNamedMessageHandler(OverMessage, OnGameOver);
            manager.CustomMessagingManager.RegisterNamedMessageHandler(RestartMessage, OnRestart);
            manager.CustomMessagingManager.RegisterNamedMessageHandler(BarrelMessage, OnBarrel);
        }

        public void PublishWave(int wave)
        {
            _wave = wave;
            Debug.Log("[Net] wave " + wave + " started");
            Broadcast(WaveMessage, wave);
        }

        public void PublishBossHealth(int current)
        {
            _bossHealth = current;
            Broadcast(BossMessage, current);
        }

        public void PublishGameOver(int wave, int kills, float seconds)
        {
            if (_manager.ConnectedClientsIds.Count == 0)
            {
                return;
            }

            using var writer = new FastBufferWriter(sizeof(int) + sizeof(int) + sizeof(float), Allocator.Temp);
            writer.WriteValueSafe(wave);
            writer.WriteValueSafe(kills);
            writer.WriteValueSafe(seconds);
            _manager.CustomMessagingManager.SendNamedMessageToAll(
                OverMessage,
                writer,
                NetworkDelivery.ReliableSequenced
            );
        }

        public void PublishBarrel(int barrelIndex)
        {
            Broadcast(BarrelMessage, barrelIndex + 1);
        }

        public void PublishRestart()
        {
            _wave = 0;
            _bossHealth = 0;
            Broadcast(RestartMessage, 1);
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

        private void OnBarrel(ulong senderId, FastBufferReader reader)
        {
            reader.ReadValueSafe(out int shifted);
            BarrelReceived?.Invoke(shifted - 1);
        }

        private void OnRestart(ulong senderId, FastBufferReader reader) => RestartReceived?.Invoke();

        private void OnGameOver(ulong senderId, FastBufferReader reader)
        {
            reader.ReadValueSafe(out int wave);
            reader.ReadValueSafe(out int kills);
            reader.ReadValueSafe(out float seconds);
            GameOverReceived?.Invoke(wave, kills, seconds);
        }
    }
}
