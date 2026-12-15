using System;
using System.Collections.Generic;
using ALS.Combat;
using ALS.Core;
using ALS.Enemies;
using ALS.Net;

namespace ALS.Game
{
    public class NetLifeServer
    {
        private readonly TeamLife _life = new TeamLife();
        private readonly List<ulong> _revived = new List<ulong>();
        private readonly Dictionary<ulong, NetPlayerAvatar> _avatars = new Dictionary<ulong, NetPlayerAvatar>();
        private readonly PlayerTargets _targets;
        private readonly WaveDirector _director;
        private readonly float _graceSeconds;
        private bool _isOver;

        public NetLifeServer(PlayerTargets targets, WaveDirector director, float graceSeconds)
        {
            _targets = targets;
            _director = director;
            _graceSeconds = graceSeconds;
        }

        public event Action Wiped;

        public void Bind()
        {
            _targets.CountChanged += _ => _director.PlayerCount = _life.Count;
            _director.WaveStarted += (_, _) => ReviveAll();
        }

        public void Restart()
        {
            _isOver = false;
            ReviveAll();
        }

        public void Add(NetPlayerAvatar avatar)
        {
            var id = avatar.OwnerClientId;
            _avatars[id] = avatar;
            _life.Join(id);
            _targets.Add(avatar.transform);
            avatar.Health.Health.Died += () => OnDied(id);
        }

        public void Remove(NetPlayerAvatar avatar)
        {
            _targets.Remove(avatar.transform);
            _avatars.Remove(avatar.OwnerClientId);
            _life.Leave(avatar.OwnerClientId);
            CheckWiped();
        }

        private void OnDied(ulong id)
        {
            if (_avatars.TryGetValue(id, out var avatar))
            {
                _targets.Remove(avatar.transform);
                _life.MarkDead(id);
                CheckWiped();
            }
        }

        private void CheckWiped()
        {
            if (_life.IsWiped && !_isOver)
            {
                _isOver = true;
                Wiped?.Invoke();
            }
        }

        private void ReviveAll()
        {
            if (_isOver)
            {
                return;
            }

            _life.ReviveAll(_revived);
            foreach (var id in _revived)
            {
                var avatar = _avatars[id];
                avatar.Health.ResetHealth(avatar.Health.Health.Max);
                avatar.Health.GrantInvulnerability(_graceSeconds);
                _targets.Add(avatar.transform);
            }
        }
    }
}
