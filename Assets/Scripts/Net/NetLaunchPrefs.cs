using UnityEngine;

namespace ALS.Net
{
    public static class NetLaunchPrefs
    {
        private const string AddressKey = "CoopAddress";
        private const string PortKey = "CoopPort";
        private const string QueuedKey = "CoopQueued";

        public static NetLaunch LoadLast(NetLaunch fallback)
        {
            var address = PlayerPrefs.GetString(AddressKey, fallback.Address);
            var port = (ushort)PlayerPrefs.GetInt(PortKey, fallback.Port);
            return new NetLaunch(fallback.Mode, address, port);
        }

        public static void QueueClient(string address, ushort port)
        {
            PlayerPrefs.SetString(AddressKey, address);
            PlayerPrefs.SetInt(PortKey, port);
            PlayerPrefs.SetInt(QueuedKey, 1);
            PlayerPrefs.Save();
        }

        public static NetLaunch ConsumeQueued(NetLaunch fallback)
        {
            if (PlayerPrefs.GetInt(QueuedKey, 0) == 0)
            {
                return fallback;
            }

            PlayerPrefs.DeleteKey(QueuedKey);
            var last = LoadLast(fallback);
            return new NetLaunch(NetMode.Client, last.Address, last.Port);
        }
    }
}
