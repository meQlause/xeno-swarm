using UnityEngine;

namespace ALS.Net
{
    public class NetAvatarData : ScriptableObject
    {
        [SerializeField]
        private Vector3[] _spawnPoints = { new Vector3(-2f, 0f, 0f), new Vector3(2f, 0f, 0f) };

        [SerializeField]
        [Min(0.1f)]
        private float _velocitySmoothing = 12f;

        public float VelocitySmoothing => _velocitySmoothing;

        public Vector3 PointFor(ulong clientId)
        {
            return _spawnPoints[NetSlotRules.SlotFor(clientId, _spawnPoints.Length)];
        }
    }
}
