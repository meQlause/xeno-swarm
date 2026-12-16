using System;
using Unity.Netcode;
using Unity.Netcode.Transports.UTP;
using UnityEngine;

namespace ALS.Net
{
    public class NetSessionHost : MonoBehaviour
    {
        private const string ListenAddress = "0.0.0.0";

        [SerializeField]
        private NetworkManager _manager;

        [SerializeField]
        private UnityTransport _transport;

        [SerializeField]
        private NetAvatarRoster _roster;

        [SerializeField]
        private NetLaunchData _defaultLaunch;

        public NetMode Mode { get; private set; }

        public NetAvatarRoster Roster => _roster;

        public NetworkManager Manager => _manager;

        public NetLaunchData Launch => _defaultLaunch;

        private void Start()
        {
            var launch = NetLaunchParser.Parse(
                Environment.GetCommandLineArgs(),
                NetLaunchPrefs.ConsumeQueued(_defaultLaunch.ToLaunch())
            );
            Mode = launch.Mode;
            Debug.Log("[Net] mode " + Mode + " " + launch.Address + ":" + launch.Port);
            _manager.gameObject.SetActive(Mode != NetMode.Offline);
            if (Mode == NetMode.Server)
            {
                Application.targetFrameRate = _defaultLaunch.ServerFrameRate;
                _transport.SetConnectionData(launch.Address, launch.Port, ListenAddress);
                _manager.StartServer();
            }
            else if (Mode == NetMode.Client)
            {
                _transport.SetConnectionData(launch.Address, launch.Port);
                _manager.StartClient();
            }
        }

        private void OnDestroy()
        {
            if (_manager == null)
            {
                return;
            }

            _manager.Shutdown();
            Destroy(_manager.gameObject);
        }
    }
}
