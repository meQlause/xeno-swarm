using UnityEngine;

namespace ALS.Critters
{
    public class FlockCritterGroup : CritterBase
    {
        private const int DefaultMembers = 8;
        private const float DefaultScatterDistance = 9f;
        private const float DefaultOrbitRadius = 3.5f;
        private const float DefaultMoveSpeed = 6f;
        private const float DefaultTurnSharpness = 8f;

        [SerializeField]
        private GameObject _memberPrefab;

        [SerializeField]
        private int _memberCount = DefaultMembers;

        [SerializeField]
        private float _scatterRadius = FlockRules.DefaultScatterRadius;

        [SerializeField]
        private float _scatterDistance = DefaultScatterDistance;

        [SerializeField]
        private float _orbitRadius = DefaultOrbitRadius;

        [SerializeField]
        private float _moveSpeed = DefaultMoveSpeed;

        private Transform[] _members;
        private CritterAnimDriver[] _anims;
        private FlockRules _rules;
        private Vector3 _anchor;
        private float _clock;

        protected override void Begin()
        {
            _anchor = transform.position;
            var count = FlockRules.ClampMemberCount(_memberCount);
            _rules = new FlockRules(_scatterRadius, FlockRules.RegroupSeconds, _scatterDistance, _orbitRadius);
            _members = new Transform[count];
            _anims = new CritterAnimDriver[count];
            for (var index = 0; index < count; index++)
            {
                var member = CreateMember(index, count);
                _members[index] = member;
                _anims[index] = member.GetComponentInChildren<CritterAnimDriver>();
            }
        }

        protected override void Tick(float deltaTime)
        {
            _clock += deltaTime;
            if (Player != null)
            {
                _rules.Tick(deltaTime, _anchor, Player.position);
            }

            var speed = _rules.IsScattered ? _moveSpeed * 1.4f : _moveSpeed;
            for (var index = 0; index < _members.Length; index++)
            {
                StepMember(index, speed, deltaTime);
            }
        }

        private Transform CreateMember(int index, int count)
        {
            var initial = _rules.ComputeTarget(_anchor, index, count, 0f);
            var instance =
                _memberPrefab != null
                    ? Instantiate(_memberPrefab, initial, Quaternion.identity, transform)
                    : new GameObject("FlockMember").transform.gameObject;
            if (_memberPrefab == null)
            {
                instance.transform.SetParent(transform, false);
                instance.transform.position = initial;
            }

            return instance.transform;
        }

        private void StepMember(int index, float speed, float deltaTime)
        {
            var member = _members[index];
            var target = _rules.ComputeTarget(_anchor, index, _members.Length, _clock);
            var next = Vector3.MoveTowards(member.position, target, speed * deltaTime);
            var heading = next - member.position;
            heading.y = 0f;
            if (heading.sqrMagnitude > Mathf.Epsilon)
            {
                var sharpness = Data != null ? Data.TurnSharpness : DefaultTurnSharpness;
                var blend = 1f - Mathf.Exp(-sharpness * deltaTime);
                member.rotation = Quaternion.Slerp(member.rotation, Quaternion.LookRotation(heading), blend);
            }

            member.position = next;
            _anims[index]?.Apply(speed, _rules.IsScattered, true);
        }
    }
}
