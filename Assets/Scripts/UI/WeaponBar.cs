using System;
using UnityEngine;

namespace ALS.UI
{
    public class WeaponBar : MonoBehaviour
    {
        [SerializeField]
        private WeaponSlot[] _slots;

        [SerializeField]
        private UiSound _sound;

        public event Action<int> Selected;

        public void Select(int index)
        {
            for (int slot = 0; slot < _slots.Length; slot++)
            {
                _slots[slot].Highlight(slot == index);
            }

            _slots[index].Punch();
            _sound.Click();
        }

        public void SetLocked(int index, bool isLocked)
        {
            _slots[index].SetLocked(isLocked);
        }

        public bool IsLocked(int index)
        {
            return _slots[index].IsLocked;
        }

        public void SetVisible(int index, bool isVisible)
        {
            _slots[index].gameObject.SetActive(isVisible);
        }

        public void SetCooldown(int index, float remaining01)
        {
            _slots[index].SetCooldown(remaining01);
        }

        public void SetOverheated(int index, bool isOverheated)
        {
            _slots[index].SetOverheated(isOverheated);
        }

        private void Awake()
        {
            for (int index = 0; index < _slots.Length; index++)
            {
                Bind(index);
            }
        }

        private void Bind(int index)
        {
            _slots[index].Clicked += () => OnSlotClicked(index);
        }

        private void OnSlotClicked(int index)
        {
            if (_slots[index].IsLocked)
            {
                _sound.Back();
                return;
            }

            Select(index);
            Selected?.Invoke(index);
        }
    }
}
