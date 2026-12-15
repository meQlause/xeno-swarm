using System;
using System.Collections.Generic;
using ALS.Core;
using ALS.Net;
using ALS.Player;
using ALS.Progression;

namespace ALS.Game
{
    public class NetTeamServer
    {
        private readonly List<ulong> _clients = new List<ulong>();
        private readonly TeamLevelQueue _queue = new TeamLevelQueue();
        private readonly UpgradeStacks _stacks = new UpgradeStacks();
        private readonly RegenAccumulator _regen = new RegenAccumulator();
        private readonly TeamUpgradeLog _log;
        private readonly PickTimer _timer;
        private readonly WaveProgress _progress;
        private readonly NetTeamRelay _relay;
        private readonly TeamWeaponCards _cards;
        private readonly IRandomSource _random;
        private readonly CardRoller _roller;
        private readonly UpgradeDefinition[] _definitions;
        private readonly UpgradeDefinition[] _rolled;
        private readonly int[] _indices;
        private readonly UpgradeEffects _effects;
        private ulong _pickerId;
        private WeaponOffer _weapon;
        private int _offered;

        public NetTeamServer(WaveProgress progress, NetTeamRelay relay, IRandomSource random, TeamWeaponCards cards)
        {
            _progress = progress;
            _relay = relay;
            _cards = cards;
            _random = random;
            _roller = new CardRoller(random, progress.Data.ToWeights());
            _definitions = progress.Data.ToDefinitions();
            _rolled = new UpgradeDefinition[progress.Data.CardsPerLevel];
            _indices = new int[_rolled.Length];
            _log = new TeamUpgradeLog(progress.Data.Upgrades);
            _timer = new PickTimer(progress.Data.PickTimeoutSeconds);
            _effects = new UpgradeEffects(progress.Stats, _log.Healths);
        }

        public event Action<ulong, int> WeaponChosen;

        public void Bind()
        {
            _progress.LevelUp.Detach();
            _progress.Tracker.ExperienceChanged += _relay.PublishXp;
            _progress.Tracker.LeveledUp += OnLevelUp;
            _relay.PickReceived += OnPick;
            _relay.ClientConnected += SendHistoryTo;
        }

        public void Tick(float deltaTime)
        {
            var healed = _regen.Step(deltaTime, _progress.Stats.RegenPerSecond);
            for (var index = 0; healed > 0 && index < _log.Healths.Count; index++)
            {
                _log.Healths[index].Heal(healed);
            }

            if (_timer.Tick(deltaTime))
            {
                OnPick(_pickerId, RandomCard());
            }
        }

        public void Reset()
        {
            _timer.Stop();
            _queue.Reset();
            _stacks.Clear();
            _log.Clear();
            _cards.Reset();
            _offered = 0;
        }

        public void Add(NetPlayerAvatar avatar)
        {
            _clients.Add(avatar.OwnerClientId);
            _log.Enroll(avatar.Health.Health);
            TryOpen();
        }

        public void Remove(NetPlayerAvatar avatar)
        {
            _clients.Remove(avatar.OwnerClientId);
            _log.Withdraw(avatar.Health.Health);
            if (_queue.Release(avatar.OwnerClientId))
            {
                _cards.Requeue();
                _timer.Stop();
                TryOpen();
            }
        }

        private void SendHistoryTo(ulong clientId)
        {
            foreach (var upgradeIndex in _log.Taken)
            {
                _relay.SendUpgradeTo(clientId, upgradeIndex);
            }
        }

        private int RandomCard() => Math.Min((int)(_random.NextValue() * _offered), _offered - 1);

        private void OnLevelUp(int level)
        {
            _cards.Enqueue(level);
            _queue.AddLevel();
            TryOpen();
        }

        private void TryOpen()
        {
            while (_queue.TryOpen(_clients, out var pickerId))
            {
                _pickerId = pickerId;
                _weapon = _cards.Open();
                var upgradeCount = _roller.Roll(_definitions, _stacks, _rolled);
                upgradeCount = Math.Min(upgradeCount, _progress.Data.CardsPerLevel - (_weapon.IsOffered ? 1 : 0));
                for (var index = 0; index < upgradeCount; index++)
                {
                    _indices[index] = UpgradeLookup.IndexOf(_definitions, _rolled[index].UpgradeId);
                }

                _offered = upgradeCount + (_weapon.IsOffered ? 1 : 0);
                if (_offered > 0)
                {
                    _relay.PublishOffer(pickerId, _indices, upgradeCount, _weapon);
                    _timer.Start();
                    return;
                }

                _queue.TryPick(pickerId, 0, 1);
            }
        }

        private void OnPick(ulong senderId, int cardIndex)
        {
            if (!_queue.TryPick(senderId, cardIndex, _offered))
            {
                return;
            }

            _timer.Stop();
            if (_weapon.IsOffered && cardIndex == _offered - 1)
            {
                WeaponChosen?.Invoke(senderId, _weapon.CatalogIndex);
                _relay.PublishUpgrade(NetTeamRelay.NoUpgrade);
            }
            else
            {
                _stacks.Take(_rolled[cardIndex]);
                _log.Record(_indices[cardIndex]);
                _effects.Apply(_progress.Data.Upgrades[_indices[cardIndex]]);
                _relay.PublishUpgrade(_indices[cardIndex]);
            }

            TryOpen();
        }
    }
}
