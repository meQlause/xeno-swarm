using System;
using ALS.Core;
using Unity.Collections;
using Unity.Netcode;
using UnityEngine;

namespace ALS.Net
{
    public class NetGhostChannel : MonoBehaviour
    {
        private const string MessageName = "als.ghosts";
        private const int HeaderBytes = 1;

        [SerializeField]
        private NetSnapshotData _data;

        private NetworkManager _manager;
        private Func<GhostFrame[], int> _source;
        private Action<GhostFrame[], int> _sink;
        private GhostCodec _codec;
        private GhostFrame[] _frames;
        private FastBufferWriter _writer;
        private float _timer;
        private bool _hasLoggedFirst;

        public void BindServer(NetworkManager manager, Func<GhostFrame[], int> source)
        {
            Prepare(manager);
            _source = source;
            var capacity = HeaderBytes + (_data.EntriesPerPacket * GhostCodec.EntryBytes);
            _writer = new FastBufferWriter(capacity, Allocator.Persistent);
        }

        public void BindClient(NetworkManager manager, Action<GhostFrame[], int> sink)
        {
            Prepare(manager);
            _sink = sink;
            manager.CustomMessagingManager.RegisterNamedMessageHandler(MessageName, OnMessage);
        }

        private void Prepare(NetworkManager manager)
        {
            _manager = manager;
            _codec = new GhostCodec(_data.PositionStep);
            _frames = new GhostFrame[_data.MaxEntries];
        }

        private void Update()
        {
            if (_source == null)
            {
                return;
            }

            _timer += Time.unscaledDeltaTime;
            if (_timer < _data.SendInterval)
            {
                return;
            }

            _timer %= _data.SendInterval;
            if (_manager.ConnectedClientsIds.Count > 0)
            {
                SendSnapshot(_source(_frames));
            }
        }

        private void OnDestroy()
        {
            if (_writer.IsInitialized)
            {
                _writer.Dispose();
            }
        }

        private void SendSnapshot(int count)
        {
            var perPacket = _data.EntriesPerPacket;
            for (var packet = 0; packet < SnapshotChunks.PacketCount(count, perPacket); packet++)
            {
                _writer.Seek(0);
                _writer.Truncate();
                WritePacket(packet * perPacket, SnapshotChunks.EntriesIn(packet, count, perPacket));
                var clients = _manager.ConnectedClientsIds;
                _manager.CustomMessagingManager.SendNamedMessage(
                    MessageName,
                    clients,
                    _writer,
                    NetworkDelivery.UnreliableSequenced
                );
            }
        }

        private void WritePacket(int start, int entries)
        {
            _writer.WriteValueSafe((byte)entries);
            for (var index = start; index < start + entries; index++)
            {
                var frame = _frames[index];
                _writer.WriteValueSafe((ushort)frame.Key);
                _writer.WriteValueSafe(_codec.EncodeCoordinate(frame.Position.x));
                _writer.WriteValueSafe(_codec.EncodeCoordinate(frame.Position.z));
                _writer.WriteValueSafe(GhostCodec.EncodeYaw(frame.YawDegrees));
                _writer.WriteValueSafe(GhostCodec.Pack(frame.Tag));
            }
        }

        private void OnMessage(ulong senderId, FastBufferReader reader)
        {
            reader.ReadValueSafe(out byte count);
            var entries = Math.Min(count, _frames.Length);
            for (var index = 0; index < entries; index++)
            {
                reader.ReadValueSafe(out ushort id);
                reader.ReadValueSafe(out short coordinateX);
                reader.ReadValueSafe(out short coordinateZ);
                reader.ReadValueSafe(out byte yaw);
                reader.ReadValueSafe(out byte flags);
                var position = new Vector3(
                    _codec.DecodeCoordinate(coordinateX),
                    0f,
                    _codec.DecodeCoordinate(coordinateZ)
                );
                _frames[index] = new GhostFrame(id, GhostCodec.Unpack(flags), position, GhostCodec.DecodeYaw(yaw));
            }

            if (!_hasLoggedFirst)
            {
                _hasLoggedFirst = true;
                Debug.Log("[Net] first ghost snapshot received, entries=" + entries);
            }

            _sink(_frames, entries);
        }
    }
}
