using ALS.Combat;
using ALS.Core;
using UnityEngine;

namespace ALS.Game
{
    public sealed class ChapterPursuit : MonoBehaviour
    {
        [SerializeField]
        private Transform _hunter;

        [SerializeField]
        private string _begin;

        [SerializeField]
        private string _finish;

        [SerializeField]
        private float _speed = 5.2f;

        [SerializeField]
        private float _strikeDistance = 6f;

        private StoryProgress _progress;
        private Vector3 _origin;
        private float _cooldown;

        public void Bind(StoryProgress progress)
        {
            _progress = progress;
            _origin = _hunter.position;
            ResetPursuit();
        }

        public void ResetPursuit()
        {
            _hunter.position = _origin;
            _hunter.gameObject.SetActive(false);
            _cooldown = 0f;
        }

        public void Tick(Vector3 target, float time, IDamageable victim)
        {
            var pursuing = _progress.IsCompleted(_begin) && !_progress.IsCompleted(_finish);
            if (_hunter.gameObject.activeSelf != pursuing)
            {
                _hunter.gameObject.SetActive(pursuing);
            }

            if (pursuing)
            {
                Advance(target, time, victim);
            }
        }

        private void Advance(Vector3 target, float time, IDamageable victim)
        {
            var heading = Vector3.ProjectOnPlane(target - _hunter.position, Vector3.up);
            if (heading.sqrMagnitude < 0.001f)
            {
                return;
            }

            var position = _hunter.position + (heading.normalized * _speed * time);
            var layer = 1 << LayerMask.NameToLayer("Ground");
            if (Physics.Raycast(position + (Vector3.up * 45f), Vector3.down, out var ground, 90f, layer))
            {
                position.y = ground.point.y;
            }

            _hunter.SetPositionAndRotation(position, Quaternion.LookRotation(heading));
            _cooldown -= time;
            if (_cooldown <= 0f && heading.sqrMagnitude <= _strikeDistance * _strikeDistance)
            {
                victim.ReceiveDamage(new DamageInfo(24, false, target, heading.normalized));
                _cooldown = 1.5f;
            }
        }
    }
}
