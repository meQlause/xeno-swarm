using System;
using ALS.Combat;
using ALS.Core;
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
        private readonly TeamUpgradeLog _log;
        private Func<WeaponOffer, CardData> _weaponCard;
        private UpgradeEffects _effects;
        private NetworkManager _manager;

        public NetTeamClient(NetTeamRelay relay, HudRoot hud, GameData data, WaveProgress progress)
        {
            _relay = relay;
            _hud = hud;
            _data = data;
            _progress = progress;
            _log = new TeamUpgradeLog(progress.Data.Upgrades);
        }

        public void Bind(NetworkManager manager, Health sceneHealth)
        {
            _manager = manager;
            _log.Enroll(sceneHealth);
            _effects = new UpgradeEffects(_progress.Stats, _log.Healths);
            _progress.LevelUp.Detach();
            _relay.XpReceived += _hud.Experience.SetExperience;
            _relay.OfferReceived += OnOffer;
            _relay.UpgradeApplied += OnUpgrade;
        }

        public void BindWeaponCards(Func<WeaponOffer, CardData> weaponCard) => _weaponCard = weaponCard;

        public void Reset()
        {
            _log.Clear();
            _progress.Stats.Reset();
            _hud.TeamNote.Hide();
            _hud.LevelUp.Dismiss();
        }

        public void Add(NetPlayerAvatar avatar)
        {
            _log.Enroll(avatar.Health.Health);
        }

        public void Remove(NetPlayerAvatar avatar)
        {
            _log.Withdraw(avatar.Health.Health);
        }

        public void ReplaySceneHealth(Health sceneHealth) => _log.Replay(sceneHealth);

        private void OnOffer(ulong pickerId, int[] upgradeIndices, int count, WeaponOffer weapon)
        {
            if (pickerId != _manager.LocalClientId)
            {
                _hud.TeamNote.Show(_data.TeamPickNote);
                return;
            }

            var cards = new CardData[count + (weapon.IsOffered ? 1 : 0)];
            for (var index = 0; index < count; index++)
            {
                var offer = _progress.Data.Upgrades[upgradeIndices[index]];
                cards[index] = new CardData(offer.Title, offer.Description, offer.Icon, offer.Rarity);
            }

            if (weapon.IsOffered)
            {
                cards[count] = _weaponCard(weapon);
            }

            _hud.LevelUp.ShowCompact(cards, _relay.SendPick);
        }

        private void OnUpgrade(int upgradeIndex)
        {
            _hud.TeamNote.Hide();
            _hud.LevelUp.Dismiss();
            if (upgradeIndex == NetTeamRelay.NoUpgrade)
            {
                return;
            }

            _log.Record(upgradeIndex);
            _effects.Apply(_progress.Data.Upgrades[upgradeIndex]);
        }
    }
}
