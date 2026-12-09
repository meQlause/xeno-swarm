using System;
using ALS.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ALS.UI
{
    public class StoryHudView : MonoBehaviour
    {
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
        private Image _activeIcon;

        [SerializeField]
        private Sprite _shockwaveIcon;

        [SerializeField]
        private Sprite _echoIcon;

        [SerializeField]
        private Button _medkit;

        [SerializeField]
        private ActionButton _medkitRing;

        [SerializeField]
        private TMP_Text _medkitCount;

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
            _activeIcon.sprite = kind == ActiveKind.Echo ? _echoIcon : _shockwaveIcon;
        }

        public void SetActiveFill(float fill)
        {
            _activeRing.SetFill(fill);
        }

        public void SetMedkits(int count, bool canHeal)
        {
            _medkitCount.text = count.ToString();
            _medkit.interactable = count > 0 && canHeal;
        }

        public void SetMedkitFill(float fill)
        {
            _medkitRing.SetFill(fill);
        }

        public void SetMeleeFill(float fill)
        {
            if (_meleeRing != null)
            {
                _meleeRing.SetFill(fill);
            }
        }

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
