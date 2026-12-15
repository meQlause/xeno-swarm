using System.Collections.Generic;
using ALS.Combat;
using ALS.Core;
using ALS.Net;
using ALS.Progression;

namespace ALS.Game
{
    public class NetTeamServer
    {
        private readonly List<ulong> _clients = new List<ulong>();
        private readonly List<Health> _healths = new List<Health>();
        private readonly TeamLevelQueue _queue = new TeamLevelQueue();
        private readonly UpgradeStacks _stacks = new UpgradeStacks();
        private readonly WaveProgress _progress;
        private readonly NetTeamRelay _relay;
        private readonly CardRoller _roller;
        private readonly UpgradeDefinition[] _definitions;
        private readonly UpgradeDefinition[] _rolled;
        private readonly int[] _indices;
        private readonly UpgradeEffects _effects;
        private int _offered;

        public NetTeamServer(WaveProgress progress, NetTeamRelay relay, IRandomSource random)
        {
            _progress = progress;
            _relay = relay;
            _roller = new CardRoller(random, progress.Data.ToWeights());
            _definitions = progress.Data.ToDefinitions();
            _rolled = new UpgradeDefinition[progress.Data.CardsPerLevel];
            _indices = new int[_rolled.Length];
            _effects = new UpgradeEffects(progress.Stats, _healths);
        }

        public void Bind()
        {
            _progress.LevelUp.Detach();
            _progress.Tracker.ExperienceChanged += _relay.PublishXp;
            _progress.Tracker.LeveledUp += _ => OnLevelUp();
            _relay.PickReceived += OnPick;
        }

        public void Add(NetPlayerAvatar avatar)
        {
            _clients.Add(avatar.OwnerClientId);
            _healths.Add(avatar.Health.Health);
            TryOpen();
        }

        public void Remove(NetPlayerAvatar avatar)
        {
            _clients.Remove(avatar.OwnerClientId);
            _healths.Remove(avatar.Health.Health);
            if (_queue.Release(avatar.OwnerClientId))
            {
                TryOpen();
            }
        }

        private void OnLevelUp()
        {
            _queue.AddLevel();
            TryOpen();
        }

        private void TryOpen()
        {
            while (_queue.TryOpen(_clients, out var pickerId))
            {
                _offered = _roller.Roll(_definitions, _stacks, _rolled);
                for (var index = 0; index < _offered; index++)
                {
                    _indices[index] = UpgradeLookup.IndexOf(_definitions, _rolled[index].UpgradeId);
                }

                if (_offered > 0)
                {
                    _relay.PublishOffer(pickerId, _indices, _offered);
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

            _stacks.Take(_rolled[cardIndex]);
            _effects.Apply(_progress.Data.Upgrades[_indices[cardIndex]]);
            _relay.PublishUpgrade(_indices[cardIndex]);
            TryOpen();
        }
    }
}
