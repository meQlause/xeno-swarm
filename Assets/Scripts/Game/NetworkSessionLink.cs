using ALS.Net;
using UnityEngine;

namespace ALS.Game
{
    [DefaultExecutionOrder(LinkOrder)]
    public class NetworkSessionLink : MonoBehaviour
    {
        private const int LinkOrder = 100;

        [SerializeField]
        private GameBootstrap _bootstrap;

        [SerializeField]
        private NetSessionHost _session;

        [SerializeField]
        private Transform _scenePlayer;

        private void Start()
        {
            if (_session.Mode == NetMode.Offline)
            {
                return;
            }

            _bootstrap.Targets.Remove(_scenePlayer);
            _session.PlayerJoined += _bootstrap.Targets.Add;
            _session.PlayerLeft += _bootstrap.Targets.Remove;
        }
    }
}
