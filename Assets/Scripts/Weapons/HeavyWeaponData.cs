using UnityEngine;

namespace ALS.Weapons
{
    [CreateAssetMenu(menuName = "ALS/Heavy Weapon", fileName = "HeavyWeapon")]
    public class HeavyWeaponData : ScriptableObject
    {
        [SerializeField]
        private string _id;

        [SerializeField]
        private string _title;

        [SerializeField]
        private FireStyle _style;

        [SerializeField]
        private WeaponCategory _category;

        [SerializeField]
        private WeaponData _bolt;

        [SerializeField]
        private ShotLook _look;

        [SerializeField]
        private float _fireRate = 6f;

        [SerializeField]
        [Min(1)]
        private int _magazineSize = 30;

        [SerializeField]
        private int _maxReserve = 120;

        [SerializeField]
        private float _reloadSeconds = 1.6f;

        [SerializeField]
        [Min(1)]
        private int _ammoPerShot = 1;

        [SerializeField]
        [Min(1)]
        private int _pellets = 1;

        [SerializeField]
        private float _pelletFanDegrees = 4f;

        [SerializeField]
        private float _chargeSeconds;

        [SerializeField]
        private float _lobRange = 14f;

        [SerializeField]
        private float _lobSeconds = 0.8f;

        [SerializeField]
        private float _lobGravity = 20f;

        [SerializeField]
        private float _coneRange = 5.5f;

        [SerializeField]
        private float _coneHalfAngle = 20f;

        [SerializeField]
        private float _burnSeconds = 3f;

        [SerializeField]
        private float _burnTickSeconds = 0.5f;

        [SerializeField]
        private int _burnDamagePerTick = 2;

        [SerializeField]
        private int _burnCapacity = 32;

        [SerializeField]
        private int _scrapPrice = 250;

        [SerializeField]
        private int _refillPrice = 60;

        [SerializeField]
        private bool _isListedInShop;

        [SerializeField]
        [Range(0.1f, 1f)]
        private float _pickupReserveShare = 0.5f;

        [SerializeField]
        private SignatureInfo _signature;

        [SerializeField]
        private HeavySpecialSpec _special = new HeavySpecialSpec();

        public string WeaponId => _id;

        public string Title => _title;

        public FireStyle Style => _style;

        public WeaponCategory Category => _category;

        public WeaponData Bolt => _bolt;

        public ShotLook Look => _look;

        public float FireRate => _fireRate;

        public int MagazineSize => _magazineSize;

        public int MaxReserve => _maxReserve;

        public float ReloadSeconds => _reloadSeconds;

        public int AmmoPerShot => _ammoPerShot;

        public int Pellets => _pellets;

        public float PelletFanDegrees => _pelletFanDegrees;

        public float ChargeSeconds => _chargeSeconds;

        public float LobRange => _lobRange;

        public float LobSeconds => _lobSeconds;

        public float LobGravity => _lobGravity;

        public float ConeRange => _coneRange;

        public float ConeHalfAngle => _coneHalfAngle;

        public float BurnSeconds => _burnSeconds;

        public float BurnTickSeconds => _burnTickSeconds;

        public int BurnDamagePerTick => _burnDamagePerTick;

        public int BurnCapacity => _burnCapacity;

        public int ScrapPrice => _scrapPrice;

        public int RefillPrice => _refillPrice;

        public bool IsListedInShop => _isListedInShop;

        public SignatureInfo Signature => _signature;

        public float SpinUpSeconds => _special.SpinUpSeconds;

        public int ChainTargets => _special.ChainTargets;

        public float ChainRange => _special.ChainRange;

        public int RicochetBounces => _special.RicochetBounces;

        public int MaxActiveMines => _special.MaxActiveMines;

        public float MineTriggerRadius => _special.MineTriggerRadius;

        public float VortexRadius => _special.VortexRadius;

        public float VortexDuration => _special.VortexDuration;

        public float VortexPullSpeed => _special.VortexPullSpeed;

        public float DroneDuration => _special.DroneDuration;

        public float DroneOrbitRadius => _special.DroneOrbitRadius;

        public float DroneRange => _special.DroneRange;

        public bool IsCharged => _chargeSeconds > 0f;

        public int PickupReserve => Mathf.RoundToInt(_maxReserve * _pickupReserveShare);

        public float ShotsPerSecond(float rateBonus) =>
            (IsCharged ? 1f / _chargeSeconds : _fireRate) * (1f + rateBonus);
    }
}
