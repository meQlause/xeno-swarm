using ALS.Combat;
using ALS.Core;
using UnityEngine;

namespace ALS.Enemies
{
    internal sealed class BossGhost
    {
        private readonly BossSpawner _bosses;
        private readonly GhostSettings _settings;
        private BossController _boss;
        private Vector3 _target;
        private float _targetYaw;
        private float _lastSeen;
        private BossAttack _attack;
        private bool _isDying;

        internal BossGhost(BossSpawner bosses, GhostSettings settings)
        {
            _bosses = bosses;
            _settings = settings;
        }

        private bool IsShown => _boss != null && _boss.gameObject.activeSelf;

        internal void Receive(GhostFrame frame, int wave, float now)
        {
            if (!IsShown)
            {
                _boss = _bosses.ShowGhost(wave, frame.Position);
                _boss.transform.rotation = Quaternion.Euler(0f, frame.YawDegrees, 0f);
                _isDying = false;
            }

            _lastSeen = now;
            _target = frame.Position;
            _targetYaw = frame.YawDegrees;
            _attack = (BossAttack)frame.Tag.Variant;
            if (frame.Tag.State == GhostState.Dying && !_isDying)
            {
                _isDying = true;
                _boss.Health.Damage(new DamageInfo(_boss.Health.Current, false, _target, Vector3.up));
            }
        }

        internal void Show(BossCue cue)
        {
            if (IsShown && !_isDying)
            {
                _boss.ShowCue(cue);
            }
        }

        internal void Hide()
        {
            if (IsShown)
            {
                _boss.Dismiss();
            }
        }

        internal bool TryGetPosition(out Vector3 position)
        {
            position = IsShown ? _boss.transform.position : default;
            return IsShown;
        }

        internal void MirrorHealth(int current)
        {
            if (IsShown && !_isDying)
            {
                _boss.Health.Mirror(current);
            }
        }

        internal void Step(float deltaTime, float now)
        {
            if (!IsShown)
            {
                return;
            }

            if (now - _lastSeen > _settings.StaleSeconds)
            {
                _boss.Dismiss();
                return;
            }

            var body = _boss.transform;
            var blend = GhostRules.Blend(_settings.FollowRate, deltaTime);
            _target.y = body.position.y;
            body.position = GhostRules.Follow(body.position, _target, blend, _settings.TeleportDistance);
            var yaw = GhostRules.FollowYaw(body.eulerAngles.y, _targetYaw, blend);
            body.rotation = Quaternion.Euler(0f, yaw, 0f);
            _boss.ShowGhost(deltaTime, _attack);
        }
    }
}
