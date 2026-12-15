using UnityEngine;

namespace ALS.Net
{
    public class NetSnapshotData : ScriptableObject
    {
        [SerializeField]
        [Min(1f)]
        private float _sendRate = 15f;

        [SerializeField]
        [Min(1)]
        private int _entriesPerPacket = 96;

        [SerializeField]
        [Min(2)]
        private int _maxEntries = 320;

        [SerializeField]
        [Min(0.001f)]
        private float _positionStep = 0.05f;

        public float SendInterval => 1f / _sendRate;

        public int EntriesPerPacket => _entriesPerPacket;

        public int MaxEntries => _maxEntries;

        public float PositionStep => _positionStep;
    }
}
