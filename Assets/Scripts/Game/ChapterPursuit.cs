using System;
using ALS.Combat;
using ALS.Core;
using UnityEngine;

namespace ALS.Game
{
    public sealed class ChapterPursuit : MonoBehaviour
    {
        private const float MarkerLift = 0.1f;

        [SerializeField]
        private Transform _hunter;

        [SerializeField]
        private string _begin;

        [SerializeField]
        private string _finish;

        [SerializeField]
        private string[] _gates = Array.Empty<string>();

        [SerializeField]
        private string _cue = "Leviathan! Keep moving.";

        [SerializeField]
        private Material _warning;

        [SerializeField]
        private PursuitTuning _tuning = new PursuitTuning();

        private StoryProgress _progress;
        private PursuitPace _pace;
        private PursuitLunge _lunge;
        private Transform _marker;
        private Vector3 _origin;
        private float _biteCooldown;
        private int _lastHealth;
        private CheckpointTrack _track;
        private bool _isResumed;

        public event Action<string> Resumed;

        public void Bind(StoryProgress progress, CheckpointTrack track)
        {
            _progress = progress;
            _track = track;
            Rewind();
            _origin = _hunter.position;
            _pace = new PursuitPace(_tuning);
            _lunge = new PursuitLunge(_tuning);
            _marker = PursuitMarker.Create(transform, _tuning.LungeRadius, _warning);
            _hunter.gameObject.SetActive(false);
        }

        public void ResetPursuit()
        {
            if (_hunter.gameObject.activeSelf)
            {
                _pace.Fail();
            }

            Retire();
            Rewind();
        }

        public void Tick(Vector3 target, float time, IDamageable victim)
        {
            var isPursuing = _progress.IsCompleted(_begin) && !_progress.IsCompleted(_finish);
            if (!isPursuing)
            {
                Retire();
                return;
            }

            if (!_hunter.gameObject.activeSelf)
            {
                Emerge(target, HealthOf(victim));
            }

            Advance(target, time, victim);
        }

        private static int HealthOf(IDamageable victim)
        {
            return victim is HealthComponent body ? body.Health.Current : 0;
        }

        private void Rewind()
        {
            _isResumed = Array.IndexOf(_gates, _track.Current) >= 0;
            if (!_isResumed)
            {
                _progress.ReopenUnfinished(_begin, _finish);
            }
        }

        private void Retire()
        {
            _hunter.gameObject.SetActive(false);
            _marker.gameObject.SetActive(false);
            _lunge.Reset();
            _biteCooldown = 0f;
        }

        private void Emerge(Vector3 target, int health)
        {
            _hunter.position = _origin;
            FallBack(target, _tuning.StartGap);
            _hunter.gameObject.SetActive(true);
            _lastHealth = health;
            if (_isResumed)
            {
                _isResumed = false;
                Resumed?.Invoke(_cue);
            }
        }

        private void FallBack(Vector3 target, float gap)
        {
            var away = Vector3.ProjectOnPlane(_hunter.position - target, Vector3.up);
            var heading = away.sqrMagnitude > Mathf.Epsilon ? away.normalized : -_hunter.forward;
            _hunter.position = GroundProbe.Settle(target + (heading * gap));
        }

        private void Advance(Vector3 target, float time, IDamageable victim)
        {
            if (HealthOf(victim) < _lastHealth)
            {
                _pace.Provoke();
            }

            _pace.Tick(time);
            var path = Vector3.ProjectOnPlane(target - _hunter.position, Vector3.up);
            Move(path, time);
            Lunge(target, time, victim);
            Bite(target, time, victim);
            _lastHealth = HealthOf(victim);
        }

        private void Move(Vector3 path, float time)
        {
            if (_lunge.IsTelling || path.sqrMagnitude < Mathf.Epsilon)
            {
                return;
            }

            var step = Mathf.Min(_pace.Speed(path.magnitude) * time, path.magnitude);
            var position = GroundProbe.Settle(_hunter.position + (path.normalized * step));
            _hunter.SetPositionAndRotation(position, Quaternion.LookRotation(path));
        }

        private void Lunge(Vector3 target, float time, IDamageable victim)
        {
            if (_lunge.TryBegin(GapTo(target)))
            {
                _marker.position = target + (Vector3.up * MarkerLift);
                _marker.gameObject.SetActive(true);
            }

            if (!_lunge.Tick(time))
            {
                return;
            }

            _marker.gameObject.SetActive(false);
            if (Vector3.ProjectOnPlane(target - _marker.position, Vector3.up).magnitude <= _tuning.LungeRadius)
            {
                Hurt(target, victim);
            }

            FallBack(target, _tuning.LungeResetGap);
        }

        private void Bite(Vector3 target, float time, IDamageable victim)
        {
            _biteCooldown -= time;
            if (_biteCooldown <= 0f && !_lunge.IsTelling && GapTo(target) <= _tuning.BiteDistance)
            {
                _biteCooldown = _tuning.BiteCooldownSeconds;
                Hurt(target, victim);
            }
        }

        private float GapTo(Vector3 target)
        {
            return Vector3.ProjectOnPlane(target - _hunter.position, Vector3.up).magnitude;
        }

        private void Hurt(Vector3 target, IDamageable victim)
        {
            victim.ReceiveDamage(new DamageInfo(_tuning.Damage, false, target, _hunter.forward));
        }
    }
}
