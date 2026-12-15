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

        public NetLaunch ToLaunch() => new NetLaunch(_mode, _address, _port);
    }
}
