using System.Collections.Generic;
using ALS.Core;
using ALS.Net;
using ALS.Weapons;
using UnityEngine;

namespace ALS.Game
{
    public class NetShotServer
    {
        public const int PrimarySlot = 0;

        private readonly Dictionary<ulong, ServerPlayer> _players = new Dictionary<ulong, ServerPlayer>();
        private readonly NetCombatLinks _links;
        private readonly WeaponServices _services;

        public NetShotServer(NetCombatLinks links, WeaponServices services)
        {
            _links = links;
            _services = services;
        }

        public void Bind() => _links.Fire.FireReceived += OnFire;

        public void Add(NetPlayerAvatar avatar)
        {
            var shooter = new ServerShooter(_links.WeaponData, _links.ShotLimits, _services, avatar.transform);
            _players[avatar.OwnerClientId] = new ServerPlayer(avatar, shooter);
        }

        public void Remove(NetPlayerAvatar avatar) => _players.Remove(avatar.OwnerClientId);

        public void Tick(float deltaTime)
        {
            foreach (var player in _players.Values)
            {
                player.Shooter.Tick(deltaTime);
            }
        }

        private void OnFire(ulong senderId, ShotRequest request)
        {
            var isKnown = _players.TryGetValue(senderId, out var player);
            if (!isKnown || request.WeaponSlot != PrimarySlot || player.Avatar.Health.Health.IsDead)
            {
                return;
            }

            if (player.Shooter.TryShoot(request, Time.time))
            {
                _links.Fire.Relay(senderId, request);
            }
        }

        private readonly struct ServerPlayer
        {
            public ServerPlayer(NetPlayerAvatar avatar, ServerShooter shooter)
            {
                Avatar = avatar;
                Shooter = shooter;
            }

            public NetPlayerAvatar Avatar { get; }

            public ServerShooter Shooter { get; }
        }
    }
}
