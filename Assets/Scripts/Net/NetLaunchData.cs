using UnityEngine;

namespace ALS.Net
{
    public class NetLaunchData : ScriptableObject
    {
        [SerializeField]
        private NetMode _mode = NetMode.Offline;

        [SerializeField]
        private string _address = "127.0.0.1";

        [SerializeField]
        private ushort _port = 7777;

        [SerializeField]
        private float _connectTimeoutSeconds = 10f;

        [SerializeField]
        private float _connectedHoldSeconds = 0.8f;

        [SerializeField]
        private int _serverFrameRate = 30;

        public int ServerFrameRate => _serverFrameRate;

        public float ConnectTimeoutSeconds => _connectTimeoutSeconds;

        public float ConnectedHoldSeconds => _connectedHoldSeconds;

        public NetLaunch ToLaunch() => new NetLaunch(_mode, _address, _port);
    }
}
