using ALS.Core;
using ALS.Player;
using ALS.UI;
using ALS.Weapons;
using UnityEngine;

namespace ALS.Game
{
    public class WeaponSwapHud
    {
        private readonly WeaponSwapMotion _motion = new WeaponSwapMotion();
        private readonly WeaponPortraits _portraits = new WeaponPortraits(WeaponPortraitSet.Load());
        private readonly WeaponCatalog _catalog;
        private readonly WeaponLoadout _loadout;
        private readonly PlayerController _player;
        private readonly StoryWeaponHudView _card;
        private readonly WeaponCalloutView _callout;
        private readonly WeaponFlightView _flight;
        private readonly WeaponSwapView _button;
        private WeaponGrip _grip;

        public WeaponSwapHud(
            WeaponCatalog catalog,
            WeaponLoadout loadout,
            PlayerController player,
            StoryWeaponHudView card
        )
        {
            _catalog = catalog;
            _loadout = loadout;
            _player = player;
            _card = card;
            var parent = card.transform.parent;
            _callout = WeaponCalloutView.Create(parent, Camera.main, player.transform);
            _button = WeaponSwapView.Create(parent, _portraits.Next);
            _flight = WeaponFlightView.Create(parent, _motion, _portraits.Flight);
            _flight.Connect(_button.Slot, _callout.Place, card.Slot);
            card.SetPicture(_portraits.Card);
            _grip = new WeaponGrip(loadout, false);
            _button.Pressed += OnPressed;
            _loadout.ActiveChanged += OnActiveChanged;
            _loadout.AmmoChanged += ShowAmmo;
            ShowModels();
            ShowAmmo();
        }

        public void Release()
        {
            _button.Pressed -= OnPressed;
            _loadout.ActiveChanged -= OnActiveChanged;
            _loadout.AmmoChanged -= ShowAmmo;
            _portraits.Release();
        }

        public void Tick(bool isReloading)
        {
            _grip = new WeaponGrip(_loadout, isReloading);
            if (!_player.isActiveAndEnabled)
            {
                _motion.Finish();
            }

            var wasRunning = _motion.IsRunning;
            _motion.Step(Time.deltaTime, Time.unscaledDeltaTime);
            _portraits.Tick(_motion);
            _callout.Render(_motion);
            _flight.Render();
            if (wasRunning)
            {
                _card.Render(_motion);
                _button.Render(_motion, _card.Slot);
            }
        }

        private void OnPressed() => _loadout.Toggle();

        private void OnActiveChanged()
        {
            var kind = WeaponChangeRules.Resolve(_grip, _loadout);
            _grip = new WeaponGrip(_loadout, false);
            ShowModels();
            ShowAmmo();
            if (kind != WeaponChangeKind.None)
            {
                _callout.SetWeapon(kind, TitleOf(_loadout.IsHeavyActive));
                _motion.Show(kind);
            }
        }

        private void ShowModels()
        {
            var heavyId = _loadout.HasHeavy ? _loadout.HeavyId : WeaponIds.Pistol;
            var isHeavyActive = _loadout.IsHeavyActive;
            _portraits.Show(isHeavyActive ? heavyId : WeaponIds.Pistol, isHeavyActive ? WeaponIds.Pistol : heavyId);
        }

        private void ShowAmmo()
        {
            _callout.SetMagazine(_loadout.ActiveMagazine);
            _button.SetVisible(_loadout.HasHeavy);
            var pistolRounds = _loadout.Pistol.Magazine + _loadout.Pistol.Reserve;
            _button.SetRounds(_loadout.IsHeavyActive ? pistolRounds : _loadout.Magazine + _loadout.Reserve);
        }

        private string TitleOf(bool isHeavy)
        {
            var data = isHeavy ? _catalog.Find(_loadout.HeavyId) : null;
            return data != null ? data.Title : _catalog.PistolTitle;
        }
    }
}
