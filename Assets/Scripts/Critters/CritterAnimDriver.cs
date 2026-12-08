using UnityEngine;

namespace ALS.Critters
{
    public class CritterAnimDriver : MonoBehaviour
    {
        private static readonly int _speedId = Animator.StringToHash("Speed");
        private static readonly int _fleeId = Animator.StringToHash("IsFleeing");
        private static readonly int _airborneId = Animator.StringToHash("IsAirborne");

        [SerializeField]
        private Animator _animator;

        private bool _hasSpeed;
        private bool _hasFlee;
        private bool _hasAirborne;

        public void Apply(float speed, bool isFleeing, bool isAirborne)
        {
            if (_animator == null)
            {
                return;
            }

            if (_hasSpeed)
            {
                _animator.SetFloat(_speedId, speed);
            }

            if (_hasFlee)
            {
                _animator.SetBool(_fleeId, isFleeing);
            }

            if (_hasAirborne)
            {
                _animator.SetBool(_airborneId, isAirborne);
            }
        }

        private void Awake()
        {
            if (_animator == null)
            {
                _animator = GetComponentInChildren<Animator>();
            }

            CacheParameters();
        }

        private void CacheParameters()
        {
            _hasSpeed = false;
            _hasFlee = false;
            _hasAirborne = false;
            if (_animator == null)
            {
                return;
            }

            var parameters = _animator.parameters;
            for (var index = 0; index < parameters.Length; index++)
            {
                var nameHash = parameters[index].nameHash;
                _hasSpeed |= nameHash == _speedId;
                _hasFlee |= nameHash == _fleeId;
                _hasAirborne |= nameHash == _airborneId;
            }
        }
    }
}
