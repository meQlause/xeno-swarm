using ALS.Net;
using ALS.UI;
using Unity.Netcode;
using UnityEngine;

namespace ALS.Game
{
    public class NetConnectScreen
    {
        private const string ConnectingText = "CONNECTING TO SERVER...";
        private const string ConnectedText = "CONNECTED";
        private const string FailedText = "CONNECTION FAILED";
        private const string LostText = "DISCONNECTED FROM SERVER";

        private readonly NetworkManager _manager;
        private readonly CoopStatusView _view;
        private readonly ConnectAttempt _attempt;
        private readonly float _holdSeconds;
        private ConnectPhase _shown = ConnectPhase.Connecting;
        private float _hideTimer;

        public NetConnectScreen(NetworkManager manager, Transform parent, NetLaunchData launch)
        {
            _manager = manager;
            _holdSeconds = launch.ConnectedHoldSeconds;
            _attempt = new ConnectAttempt(launch.ConnectTimeoutSeconds);
            _view = CoopStatusView.Create(parent);
            _view.SetStatus(ConnectingText);
            _view.BackPressed += Leave;
            manager.OnClientConnectedCallback += OnConnected;
            manager.OnClientDisconnectCallback += OnDisconnected;
            manager.OnTransportFailure += OnTransportFailure;
        }

        public void Tick(float deltaSeconds)
        {
            _attempt.Tick(deltaSeconds);
            if (_attempt.Phase != _shown)
            {
                _shown = _attempt.Phase;
                Present();
            }

            if (_hideTimer > 0f)
            {
                _hideTimer -= deltaSeconds;
                if (_hideTimer <= 0f)
                {
                    _view.Hide();
                }
            }
        }

        private void Present()
        {
            if (_shown == ConnectPhase.Connected)
            {
                _view.SetStatus(ConnectedText);
                _hideTimer = _holdSeconds;
                return;
            }

            _manager.Shutdown();
            _view.Show();
            _view.SetStatus(_shown == ConnectPhase.Lost ? LostText : FailedText);
        }

        private void OnConnected(ulong clientId)
        {
            if (clientId == _manager.LocalClientId)
            {
                _attempt.MarkConnected();
            }
        }

        private void OnDisconnected(ulong clientId) => _attempt.MarkLost();

        private void OnTransportFailure() => _attempt.MarkLost();

        private void Leave()
        {
            _manager.Shutdown();
            SceneRestart.LoadMenu();
        }
    }
}
