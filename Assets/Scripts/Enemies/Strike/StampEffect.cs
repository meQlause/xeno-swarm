using System;
using UnityEngine;

namespace ALS.Enemies
{
    public sealed class StampEffect : MonoBehaviour
    {
        [SerializeField]
        private EffectLayer[] _layers = Array.Empty<EffectLayer>();

        public void Burst(Vector3 position, Quaternion rotation)
        {
            transform.SetPositionAndRotation(position, rotation);
            var yaw = rotation.eulerAngles.y;
            foreach (var layer in _layers)
            {
                layer.Burst(yaw);
            }
        }

        public void Flow(Vector3 position, Quaternion rotation, float deltaTime)
        {
            transform.SetPositionAndRotation(position, rotation);
            var yaw = rotation.eulerAngles.y;
            foreach (var layer in _layers)
            {
                layer.Flow(deltaTime, yaw);
            }
        }
    }
}
