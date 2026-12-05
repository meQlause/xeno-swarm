using System;
using UnityEngine;

namespace ALS.Weapons
{
    public class HeavyPickup : MonoBehaviour
    {
        [SerializeField]
        private string _id;

        [SerializeField]
        private string _weaponId;

        [SerializeField]
        private HeavyModels _models;

        [SerializeField]
        private float _contactDistance = 1.2f;

        [SerializeField]
        private float _rearmDistance = 2.4f;

        private Transform _player;
        private bool _isArmed = true;

        public event Action<HeavyPickup> Touched;

        public string PickupId => _id ?? string.Empty;

        public HeavyStack Stack { get; private set; }

        public string WeaponId => Stack.HasWeapon ? Stack.WeaponId : _weaponId;

        public bool HasStack => Stack.HasWeapon;

        public void Bind(Transform player)
        {
            _player = player;
            _models.Show(WeaponId);
        }

        public void Place(HeavyStack stack, Vector3 position)
        {
            Stack = stack;
            _isArmed = false;
            transform.position = position;
            _models.Show(stack.WeaponId);
        }

        private void Update()
        {
            var offset = _player.position - transform.position;
            offset.y = 0f;
            var distance = offset.magnitude;
            _isArmed = HeavyPickupRules.IsArmed(_isArmed, distance, _rearmDistance);
            if (HeavyPickupRules.IsTouching(_isArmed, distance, _contactDistance))
            {
                Touched?.Invoke(this);
            }
        }
    }
}
