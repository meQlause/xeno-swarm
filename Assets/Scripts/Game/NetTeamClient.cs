using ALS.Combat;
using ALS.Net;
using ALS.Progression;
using ALS.UI;
using Unity.Netcode;

namespace ALS.Game
{
    public class NetTeamClient
    {
        private readonly NetTeamRelay _relay;
        private readonly HudRoot _hud;
        private readonly GameData _data;
        private readonly WaveProgress _progress;
        private UpgradeEffects _effects;
        private NetworkManager _manager;

        public NetTeamClient(NetTeamRelay relay, HudRoot hud, GameData data, WaveProgress progress)
        {
            _relay = relay;
            _hud = hud;
            _data = data;
            _progress = progress;
        }

        public void Bind(NetworkManager manager, Health sceneHealth)
        {
            _manager = manager;
            _effects = new UpgradeEffects(_progress.Stats, new[] { sceneHealth });
            _progress.LevelUp.Detach();
            _relay.XpReceived += _hud.Experience.SetExperience;
            _relay.OfferReceived += OnOffer;
            _relay.UpgradeApplied += OnUpgrade;
        }

        private void OnOffer(ulong pickerId, int[] upgradeIndices, int count)
        {
            if (pickerId != _manager.LocalClientId)
            {
                _hud.TeamNote.Show(_data.TeamPickNote);
                return;
            }

            var cards = new CardData[count];
            for (var index = 0; index < count; index++)
            {
                var offer = _progress.Data.Upgrades[upgradeIndices[index]];
                cards[index] = new CardData(offer.Title, offer.Description, offer.Icon, offer.Rarity);
            }

            _hud.LevelUp.ShowCompact(cards, _relay.SendPick);
        }

        private void OnUpgrade(int upgradeIndex)
        {
            _hud.TeamNote.Hide();
            _effects.Apply(_progress.Data.Upgrades[upgradeIndex]);
        }
    }
}
