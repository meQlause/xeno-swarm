using System;
using System.Collections.Generic;
using ALS.Core;
using ALS.Enemies;
using ALS.Map;
using ALS.Net;
using UnityEngine;

namespace ALS.Game
{
    public class NetSupplyServer
    {
        private readonly List<NetPlayerAvatar> _avatars = new List<NetPlayerAvatar>();
        private readonly WaveArsenal _arsenal;
        private readonly NetShotServer _shots;
        private readonly NetFireChannel _fire;
        private readonly WaveWeaponPool _pool;
        private readonly IRandomSource _random;
        private readonly Func<Vector3, bool> _isWalkable;
        private NetPlayerAvatar _collector;

        public NetSupplyServer(
            WaveArsenal arsenal,
            NetShotServer shots,
            NetFireChannel fire,
            (WaveWeaponPool Pool, IRandomSource Random, Func<Vector3, bool> IsWalkable) rules
        )
        {
            _arsenal = arsenal;
            _shots = shots;
            _fire = fire;
            _pool = rules.Pool;
            _random = rules.Random;
            _isWalkable = rules.IsWalkable;
        }

        private SupplyDropPod Pod => _arsenal.Flow.Pod;

        public void Bind(WaveDirector director) => director.WaveCleared += OnWaveCleared;

        public void Add(NetPlayerAvatar avatar) => _avatars.Add(avatar);

        public void Remove(NetPlayerAvatar avatar) => _avatars.Remove(avatar);

        public void Reset()
        {
            if (Pod != null)
            {
                Pod.Withdraw();
            }

            _fire.PublishPod(new PodNotice(false, 0, Vector3.zero));
        }

        public void Tick()
        {
            if (Pod == null || !Pod.IsAvailable)
            {
                return;
            }

            foreach (var avatar in _avatars)
            {
                if (avatar.Health.Health.IsDead)
                {
                    continue;
                }

                _collector = avatar;
                Pod.Tick(avatar.transform.position);
                if (!Pod.IsAvailable)
                {
                    return;
                }
            }
        }

        private void OnWaveCleared(int waveCleared)
        {
            _shots.RefillAll();
            var isDue = WavePodRules.ShouldSpawnPod(waveCleared, _arsenal.PodWaveInterval);
            var picked = isDue && Pod != null && _avatars.Count > 0 ? _pool.Pick(waveCleared + 1, string.Empty) : null;
            if (picked == null)
            {
                return;
            }

            var range = new Vector2(_arsenal.PodMinRadius, _arsenal.PodMaxRadius);
            var landing = WavePodRules.PickPodPosition(Centroid(), range, _isWalkable, _random);
            Pod.Launch(landing, picked.WeaponId, null, OnCollected);
            var index = _arsenal.Catalog.IndexOf(picked.WeaponId);
            _fire.PublishPod(new PodNotice(true, index, landing));
        }

        private Vector3 Centroid()
        {
            var sum = Vector3.zero;
            foreach (var avatar in _avatars)
            {
                sum += avatar.transform.position;
            }

            return sum / _avatars.Count;
        }

        private void OnCollected(string weaponId)
        {
            _shots.Equip(_collector.OwnerClientId, _arsenal.Catalog.Find(weaponId));
            _fire.PublishPod(new PodNotice(false, 0, Vector3.zero));
        }
    }
}
