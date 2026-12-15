using System;
using System.Collections.Generic;
using ALS.Core;
using ALS.Progression;
using ALS.UI;
using ALS.Weapons;

namespace ALS.Game
{
    public class LevelUpFlow
    {
        private readonly GameStateMachine _states;
        private readonly HudRoot _hud;
        private readonly ProgressionData _data;
        private readonly CardRoller _roller;
        private readonly UpgradeDefinition[] _definitions;
        private readonly UpgradeDefinition[] _rolled;
        private readonly UpgradeData[] _offers;
        private readonly UpgradeStacks _stacks = new UpgradeStacks();
        private readonly PendingLevelUps _pending = new PendingLevelUps();
        private readonly Queue<int> _pendingLevels = new Queue<int>();
        private UpgradeEffects _effects;
        private ExperienceTracker _tracker;
        private WaveWeaponChoice _weaponChoice;
        private HeavyWeaponData _weaponOffer;
        private int _weaponOfferIndex = -1;

        public LevelUpFlow(GameStateMachine states, HudRoot hud, ProgressionData data, CardRoller roller)
        {
            _states = states;
            _hud = hud;
            _data = data;
            _roller = roller;
            _definitions = data.ToDefinitions();
            _rolled = new UpgradeDefinition[data.CardsPerLevel];
            _offers = new UpgradeData[data.CardsPerLevel];
        }

        public void Bind(ExperienceTracker tracker, UpgradeEffects effects)
        {
            _effects = effects;
            _tracker = tracker;
            tracker.LeveledUp += OnLeveledUp;
        }

        public void Detach() => _tracker.LeveledUp -= OnLeveledUp;

        public void BindWeaponChoice(WaveWeaponChoice weaponChoice) => _weaponChoice = weaponChoice;

        private void OnLeveledUp(int level)
        {
            _pendingLevels.Enqueue(level);
            _pending.Add();
            if (!_pending.IsOpen)
            {
                OpenNext();
            }
        }

        private void OpenNext()
        {
            if (!_pending.TryOpen())
            {
                Resume();
                return;
            }

            var level = _pendingLevels.Count > 0 ? _pendingLevels.Dequeue() : 0;
            var count = _roller.Roll(_definitions, _stacks, _rolled);
            var cards = BuildCards(count, level);
            if (cards.Length == 0)
            {
                _pending.Close();
                OpenNext();
                return;
            }

            _states.TryEnter(GameState.LevelUp);
            _hud.PauseButton.gameObject.SetActive(false);
            _hud.LevelUp.Show(cards, OnPicked);
        }

        private CardData[] BuildCards(int count, int level)
        {
            _weaponOffer = null;
            _weaponOfferIndex = -1;
            CardData weaponCard = default;
            HeavyWeaponData weapon = null;
            var hasWeapon = _weaponChoice != null && _weaponChoice.TryBuildOffer(level, out weaponCard, out weapon);
            var total = hasWeapon ? Math.Min(_data.CardsPerLevel, count + 1) : count;
            var cards = new CardData[total];
            var passiveCount = hasWeapon ? total - 1 : total;
            for (var index = 0; index < passiveCount; index++)
            {
                _offers[index] = FindUpgrade(_rolled[index].UpgradeId);
                var offer = _offers[index];
                cards[index] = new CardData(offer.Title, offer.Description, offer.Icon, offer.Rarity);
            }

            if (hasWeapon && total > 0)
            {
                _weaponOfferIndex = total - 1;
                _weaponOffer = weapon;
                cards[_weaponOfferIndex] = weaponCard;
            }

            return cards;
        }

        private UpgradeData FindUpgrade(string upgradeId)
        {
            foreach (var upgrade in _data.Upgrades)
            {
                if (upgrade.UpgradeId == upgradeId)
                {
                    return upgrade;
                }
            }

            return null;
        }

        private void OnPicked(int index)
        {
            if (index == _weaponOfferIndex && _weaponOffer != null)
            {
                _weaponChoice.ApplyOffer(_weaponOffer);
            }
            else
            {
                _stacks.Take(_rolled[index]);
                _effects.Apply(_offers[index]);
            }

            _weaponOffer = null;
            _weaponOfferIndex = -1;
            _pending.Close();
            OpenNext();
        }

        private void Resume()
        {
            _states.TryEnter(GameState.Playing);
            _hud.PauseButton.gameObject.SetActive(true);
        }
    }
}
