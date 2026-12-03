using ALS.Core;
using ALS.Progression;
using ALS.UI;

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
        private UpgradeEffects _effects;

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
            tracker.LeveledUp += OnLeveledUp;
        }

        private void OnLeveledUp(int level)
        {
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

            var count = _roller.Roll(_definitions, _stacks, _rolled);
            if (count == 0)
            {
                _pending.Close();
                OpenNext();
                return;
            }

            _states.TryEnter(GameState.LevelUp);
            _hud.PauseButton.gameObject.SetActive(false);
            _hud.LevelUp.Show(BuildCards(count), OnPicked);
        }

        private CardData[] BuildCards(int count)
        {
            var cards = new CardData[count];
            for (var index = 0; index < count; index++)
            {
                _offers[index] = FindUpgrade(_rolled[index].UpgradeId);
                var offer = _offers[index];
                cards[index] = new CardData(offer.Title, offer.Description, offer.Icon, offer.Rarity);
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
            _stacks.Take(_rolled[index]);
            _effects.Apply(_offers[index]);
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
