using System;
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

        public event Action InteractPressed;

        public void SetScrap(int amount)
        {
            _scrap.text = amount.ToString();
        }

        public void SetEmber(int amount)
        {
            _ember.text = amount.ToString();
        }

        public void ShowInteract(bool isVisible)
        {
            _interact.gameObject.SetActive(isVisible);
        }

        private void Awake()
        {
            _interact.onClick.AddListener(() => InteractPressed?.Invoke());
        }
    }
}
