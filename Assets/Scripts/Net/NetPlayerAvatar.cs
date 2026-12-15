using ALS.Core;
using ALS.Player;
using Unity.Netcode;
using UnityEngine;

namespace ALS.Net
{
    public class NetPlayerAvatar : NetworkBehaviour
    {
        [SerializeField]
        private PlayerController _controller;

        public override void OnNetworkSpawn()
        {
            if (IsOwner)
            {
                _controller.Bind(new StatModifiers());
                _controller.enabled = true;
            }
        }
    }
}
