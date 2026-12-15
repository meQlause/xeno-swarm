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
        public const int HeavySlot = 1;

        private readonly Dictionary<ulong, ServerPlayer> _players = new Dictionary<ulong, ServerPlayer>();
        private readonly NetCombatLinks _links;
        private readonly WeaponServices _services;
        private readonly WaveArsenal _arsenal;
        private readonly ISpawner _spawner = new PrefabSpawner();

        public NetShotServer(NetCombatLinks links, WeaponServices services, WaveArsenal arsenal)
        {
            _links = links;
            _services = services;
            _arsenal = arsenal;
        }

        public void Bind() => _links.Fire.FireReceived += OnFire;

        public void Add(NetPlayerAvatar avatar)
        {
            var shooter = new ServerShooter(_links.WeaponData, _links.ShotLimits, _services, avatar.transform);
            var fires = new HeavyFireSet(_arsenal.Catalog, _arsenal.HeavyMount.Kit, _services, _spawner);
            var heavy = new ServerHeavy(fires, _links.ShotLimits, _services.Stats);
            _players[avatar.OwnerClientId] = new ServerPlayer(avatar, shooter, heavy);
        }

        public void Remove(NetPlayerAvatar avatar) => _players.Remove(avatar.OwnerClientId);

        public void Tick(float deltaTime)
        {
            foreach (var player in _players.Values)
            {
                player.Shooter.Tick(deltaTime);
                player.Heavy.Tick(deltaTime);
            }
        }

        public void Equip(ulong clientId, HeavyWeaponData weapon)
        {
            if (weapon == null || !_players.TryGetValue(clientId, out var player))
            {
                return;
            }

            player.Heavy.Equip(weapon);
            var index = _arsenal.Catalog.IndexOf(weapon.WeaponId);
            _links.Fire.SendArm(clientId, new ArmNotice(ArmKind.Equip, index));
        }

        public void RefillAll()
        {
            foreach (var pair in _players)
            {
                if (pair.Value.Heavy.TryRefill())
                {
                    _links.Fire.SendArm(pair.Key, new ArmNotice(ArmKind.Refill, 0));
                }
            }
        }

        public void Reset()
        {
            foreach (var player in _players.Values)
            {
                player.Heavy.Clear();
            }
        }

        private static bool TryShoot(ServerPlayer player, ShotRequest request)
        {
            return request.WeaponSlot switch
            {
                PrimarySlot => player.Shooter.TryShoot(request, Time.time),
                HeavySlot => player.Heavy.TryShoot(request, Time.time, player.Avatar.transform),
                _ => false,
            };
        }

        private void OnFire(ulong senderId, ShotRequest request)
        {
            if (!_players.TryGetValue(senderId, out var player) || player.Avatar.Health.Health.IsDead)
            {
                return;
            }

            if (TryShoot(player, request))
            {
                _links.Fire.Relay(senderId, request);
            }
        }

        private readonly struct ServerPlayer
        {
            public ServerPlayer(NetPlayerAvatar avatar, ServerShooter shooter, ServerHeavy heavy)
            {
                Avatar = avatar;
                Shooter = shooter;
                Heavy = heavy;
            }

            public NetPlayerAvatar Avatar { get; }

            public ServerShooter Shooter { get; }

            public ServerHeavy Heavy { get; }
        }
    }
}
