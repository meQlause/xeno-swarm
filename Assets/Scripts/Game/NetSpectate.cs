using Unity.Cinemachine;
using UnityEngine;

namespace ALS.Game
{
    public class NetSpectate
    {
        private readonly CinemachineCamera _camera;
        private readonly Transform _own;

        public NetSpectate(CinemachineCamera camera)
        {
            _camera = camera;
            _own = camera.Follow;
        }

        public void Watch(Transform body) => _camera.Follow = body;

        public void Restore() => _camera.Follow = _own;
    }
}
