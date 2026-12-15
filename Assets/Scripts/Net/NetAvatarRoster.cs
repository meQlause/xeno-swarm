using System;
using UnityEngine;

namespace ALS.Net
{
    public class NetAvatarRoster : MonoBehaviour
    {
        public event Action<NetPlayerAvatar> Added;

        public event Action<NetPlayerAvatar> Removed;

        public void Add(NetPlayerAvatar avatar) => Added?.Invoke(avatar);

        public void Remove(NetPlayerAvatar avatar) => Removed?.Invoke(avatar);
    }
}
