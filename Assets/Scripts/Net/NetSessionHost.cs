using System;
using System.Collections.Generic;
using Unity.Netcode;
using Unity.Netcode.Transports.UTP;
using UnityEngine;

namespace ALS.Net
{
    public class NetSessionHost : MonoBehaviour
    {
        private const string ListenAddress = "0.0.0.0";
        private readonly Dictionary<ulong, Transform> _players = new Dictionary<ulong, Transform>();

        [SerializeField]
        private NetworkManager _manager;

        [SerializeField]
        private UnityTransport _transport;

        [SerializeField]
        private NetLaunchData _defaultLaunch;

        public event Action<Transform> PlayerJoined;

        public event Action<Transform> PlayerLeft;

        public NetMode Mode { get; private set; }

        private void Start()
        {
            var launch = NetLaunchParser.Parse(Environment.GetCommandLineArgs(), _defaultLaunch.ToLaunch());
            Mode = launch.Mode;
            _manager.gameObject.SetActive(Mode != NetMode.Offline);
            if (Mode == NetMode.Server)
            {
                _transport.SetConnectionData(launch.Address, launch.Port, ListenAddress);
                _manager.OnClientConnectedCallback += OnClientConnected;
                _manager.OnClientDisconnectCallback += OnClientDisconnected;
                _manager.StartServer();
            }
            else if (Mode == NetMode.Client)
            {
                _transport.SetConnectionData(launch.Address, launch.Port);
                _manager.StartClient();
            }
        }

        private void OnClientConnected(ulong clientId)
        {
            if (_manager.ConnectedClients.TryGetValue(clientId, out var client) && client.PlayerObject != null)
            {
                _players[clientId] = client.PlayerObject.transform;
                PlayerJoined?.Invoke(client.PlayerObject.transform);
            }
        }

        private void OnClientDisconnected(ulong clientId)
        {
            if (_players.Remove(clientId, out var player))
            {
                PlayerLeft?.Invoke(player);
            }
        }
    }
}
