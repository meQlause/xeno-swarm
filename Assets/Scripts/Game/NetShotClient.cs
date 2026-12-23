using System.Collections.Generic;
using ALS.Combat;
using ALS.Core;
using ALS.Net;
using ALS.Player;
using ALS.Weapons;
using UnityEngine;

namespace ALS.Game
{
    public class NetShotClient
    {
        private readonly NetCombatLinks _links;
        private readonly PlayerController _player;
        private readonly WaveArsenal _arsenal;
        private readonly List<Transform> _teammates = new List<Transform>();

        public NetShotClient(NetCombatLinks links, PlayerController player, WaveArsenal arsenal)
        {
            _links = links;
            _player = player;
            _arsenal = arsenal;
        }

        public void Bind(StatModifiers stats)
        {
            var random = new UnityRandomSource();
            var services = new WeaponServices(new DamageRules(random), random, stats, Camera.main.transform);
            _links.TeammateFx.Bind(_arsenal, _links.WeaponData, services, new PrefabSpawner());
            _links.SceneWeapon.Fired += () => SendShot(NetShotServer.PrimarySlot);
            _arsenal.HeavyMount.Fired += () => SendShot(NetShotServer.HeavySlot);
            _links.Fire.ShotReceived += OnTeammateShot;
        }

        public void Add(NetPlayerAvatar avatar)
        {
            if (!avatar.IsOwner)
            {
                _teammates.Add(avatar.transform);
            }
        }

        public void Remove(NetPlayerAvatar avatar) => _teammates.Remove(avatar.transform);

        private void OnTeammateShot(ShotNotice notice)
        {
            if (notice.Request.WeaponSlot > NetShotServer.HeavySlot)
            {
                return;
            }

            var shooter = ShooterNear(notice.Request.Origin);
            if (shooter != null)
            {
                _links.TeammateFx.Play(notice, shooter);
                if (shooter.TryGetComponent<NetAvatarPuppet>(out var puppet))
                {
                    puppet.Shoot();
                }
            }
        }

        private Transform ShooterNear(Vector3 origin)
        {
            Transform nearest = null;
            var best = float.MaxValue;
            foreach (var teammate in _teammates)
            {
                var distance = (teammate.position - origin).sqrMagnitude;
                if (distance < best)
                {
                    best = distance;
                    nearest = teammate;
                }
            }

            return nearest;
        }

        private void SendShot(int slot)
        {
            var yaw = ShotRules.YawOf(_player.AimDirection);
            _links.Fire.SendFire(new ShotRequest(slot, _links.SceneWeapon.Muzzle.position, yaw));
        }
    }
}
