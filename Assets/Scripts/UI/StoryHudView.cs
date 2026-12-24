using System;
using ALS.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ALS.UI
{
    public class StoryHudView : MonoBehaviour
    {
        private const string EmptyText = "EMPTY";
        private const string HealthyText = "FULL";

        [SerializeField]
        private TMP_Text _scrap;

        [SerializeField]
        private TMP_Text _ember;

        [SerializeField]
        private Button _interact;

        [SerializeField]
        private Button _active;

        [SerializeField]
        private ActionButton _activeRing;

        [SerializeField]
        private Sprite _shockwaveIcon;

        [SerializeField]
        private Sprite _echoIcon;

        [SerializeField]
        private Button _medkit;

        [SerializeField]
        private ActionButton _medkitRing;

        [SerializeField]
        private Button _melee;

        [SerializeField]
        private ActionButton _meleeRing;

        [SerializeField]
        private HeavyHudView _heavy;

        public event Action InteractPressed;

        public event Action ActivePressed;

        public event Action MedkitPressed;

        public event Action MeleePressed;

        public HeavyHudView Heavy => _heavy;

        public void SetScrap(int amount)
        {
            _scrap.text = amount.ToString();
        }

        public void SetEmber(int amount)
        {
            _ember.text = amount.ToString();
        }

        public void ShowActive(bool isVisible)
        {
            _active.gameObject.SetActive(isVisible);
        }

        public void SetActiveIcon(ActiveKind kind)
        {
            _activeRing.SetIcon(kind == ActiveKind.Echo ? _echoIcon : _shockwaveIcon);
        }

        public void SetActiveCharge(AbilityCharge charge) => _activeRing.SetCharge(charge);

        public void SetMedkits(int count, bool canHeal)
        {
            var reason = canHeal ? string.Empty : HealthyText;
            _medkitRing.SetStock(count, count > 0 ? reason : EmptyText);
            _medkit.interactable = count > 0 && canHeal;
        }

        public void SetMedkitCharge(AbilityCharge charge) => _medkitRing.SetCharge(charge);

        public void SetMeleeCharge(AbilityCharge charge) => _meleeRing.SetCharge(charge);

        public void ShowInteract(bool isVisible)
        {
            _interact.gameObject.SetActive(isVisible);
        }

        private void Awake()
        {
            _interact.onClick.AddListener(() => InteractPressed?.Invoke());
            _active.onClick.AddListener(() => ActivePressed?.Invoke());
            _medkit.onClick.AddListener(() => MedkitPressed?.Invoke());
            if (_melee != null)
            {
                _melee.onClick.AddListener(() => MeleePressed?.Invoke());
            }
        }
    }
}
