using ALS.Combat;
using Unity.Netcode;
using UnityEngine;

namespace ALS.Net
{
    public class NetHealth : NetworkBehaviour
    {
        private readonly NetworkVariable<int> _current = new NetworkVariable<int>();

        [SerializeField]
        private HealthComponent _health;

        public override void OnNetworkSpawn()
        {
            if (IsServer)
            {
                _current.Value = _health.Health.Current;
                _health.Health.Changed += (current, _) => _current.Value = current;
                return;
            }

            _current.OnValueChanged += (_, current) => _health.Health.Mirror(current);
            _health.Health.Mirror(_current.Value);
        }
    }
}
