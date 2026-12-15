using System.Collections.Generic;
using ALS.Combat;
using ALS.Net;
using ALS.Player;
using ALS.UI;
using UnityEngine;

namespace ALS.Game
{
    public class NetLifeClient
    {
        private readonly HashSet<NetPlayerAvatar> _dead = new HashSet<NetPlayerAvatar>();
        private readonly PlayerTargets _targets;
        private readonly PlayerController _scene;
        private readonly NetSpectate _spectate;
        private readonly (TeamNoteView Note, string Text) _spectateNote;
        private bool _isSpectating;

        public NetLifeClient(
            PlayerTargets targets,
            PlayerController scene,
            NetSpectate spectate,
            (TeamNoteView Note, string Text) spectateNote
        )
        {
            _targets = targets;
            _scene = scene;
            _spectate = spectate;
            _spectateNote = spectateNote;
            targets.CountChanged += _ => RefreshSpectate();
        }

        public void Add(NetPlayerAvatar avatar)
        {
            avatar.Health.Health.Changed += (_, _) => Refresh(avatar);
            if (avatar.Health.Health.IsDead)
            {
                _dead.Add(avatar);
                return;
            }

            if (!avatar.IsOwner)
            {
                _targets.Add(avatar.transform);
            }
        }

        public void Remove(NetPlayerAvatar avatar)
        {
            _dead.Remove(avatar);
            _targets.Remove(avatar.transform);
        }

        private void Refresh(NetPlayerAvatar avatar)
        {
            var isDead = avatar.Health.Health.IsDead;
            if (isDead == _dead.Contains(avatar))
            {
                return;
            }

            if (isDead)
            {
                _dead.Add(avatar);
            }
            else
            {
                _dead.Remove(avatar);
            }

            Apply(avatar, isDead);
        }

        private void Apply(NetPlayerAvatar avatar, bool isDead)
        {
            if (!avatar.IsOwner)
            {
                SetTargeted(avatar.transform, !isDead);
                return;
            }

            _isSpectating = isDead;
            SetTargeted(_scene.transform, !isDead);
            if (isDead)
            {
                BeginSpectating();
                return;
            }

            EndSpectating(avatar.SpawnPoint);
        }

        private void SetTargeted(Transform body, bool isTargeted)
        {
            _targets.Remove(body);
            if (isTargeted)
            {
                _targets.Add(body);
            }
        }

        private void BeginSpectating()
        {
            _scene.Halt();
            _scene.gameObject.SetActive(false);
            _spectateNote.Note.Show(_spectateNote.Text);
            RefreshSpectate();
        }

        private void EndSpectating(Vector3 spawnPoint)
        {
            _scene.gameObject.SetActive(true);
            _scene.enabled = true;
            _scene.Teleport(spawnPoint);
            _spectate.Restore();
            _spectateNote.Note.Hide();
        }

        private void RefreshSpectate()
        {
            if (_isSpectating && _targets.Count > 0)
            {
                _spectate.Watch(_targets.TargetAt(0).Body);
            }
        }
    }
}
