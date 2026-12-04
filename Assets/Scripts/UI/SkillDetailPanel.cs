using System;
using ALS.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ALS.UI
{
    public class SkillDetailPanel : MonoBehaviour
    {
        [SerializeField]
        private TMP_Text _title;

        [SerializeField]
        private TMP_Text _description;

        [SerializeField]
        private TMP_Text _status;

        [SerializeField]
        private Button _unlock;

        [SerializeField]
        private string _ownedText = "OWNED";

        [SerializeField]
        private string _lockedText = "LOCKED";

        [SerializeField]
        private string _costFormat = "UNLOCK  {0} EMBER";

        public event Action UnlockPressed;

        public void Show(SkillNodeData data, int ember)
        {
            _title.text = data.Title;
            _description.text = data.Description;
            var isAvailable = data.State == SkillState.Available;
            _unlock.gameObject.SetActive(isAvailable);
            _unlock.interactable = isAvailable && ember >= data.Cost;
            _status.text = StatusFor(data);
        }

        private string StatusFor(SkillNodeData data)
        {
            return data.State switch
            {
                SkillState.Owned => _ownedText,
                SkillState.Locked => _lockedText,
                _ => string.Format(_costFormat, data.Cost),
            };
        }

        private void Awake()
        {
            _unlock.onClick.AddListener(() => UnlockPressed?.Invoke());
        }
    }
}
