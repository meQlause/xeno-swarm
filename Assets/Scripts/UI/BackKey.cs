using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace ALS.UI
{
    public class BackKey : MonoBehaviour
    {
        private Action _pressed;
        private Func<bool> _isReady;
        private bool _wasReady;

        public static void Attach(GameObject owner, Func<bool> isReady, Action pressed)
        {
            var key = owner.AddComponent<BackKey>();
            key._isReady = isReady;
            key._pressed = pressed;
        }

        private void OnEnable() => _wasReady = false;

        private void Update()
        {
            var keyboard = Keyboard.current;
            var isPressed = keyboard != null && keyboard.escapeKey.wasPressedThisFrame;
            var isReady = _isReady();
            if (isPressed && isReady && _wasReady)
            {
                _pressed();
            }

            _wasReady = isReady;
        }
    }
}
