using ALS.Map;
using ALS.Player;
using ALS.Progression;
using ALS.UI;
using ALS.Weapons;
using UnityEngine;

namespace ALS.Game
{
    public class WaveArsenal : MonoBehaviour
    {
        [SerializeField]
        private WeaponCatalog _catalog;

        [SerializeField]
        private HeavyFeel _heavyFeel;

        [SerializeField]
        private HeavyMount _heavyMount;

        [SerializeField]
        private HeavyModels _heavyModels;

        [SerializeField]
        private AmmoPickup _ammoPrefab;

        [SerializeField]
        private SupplyDropPod _podPrefab;

        [SerializeField]
        private HeavyModelEntry[] _podModels;

        [SerializeField]
        private Sprite _weaponCardIcon;

        [SerializeField]
        [Min(16)]
        private int _pistolMaxReserve = 128;

        [SerializeField]
        [Range(0f, 1f)]
        private float _ammoDropChance = 0.18f;

        [SerializeField]
        [Range(0f, 1f)]
        private float _lowAmmoShare = 0.6f;

        [SerializeField]
        [Min(1)]
        private int _podWaveInterval = 2;

        [SerializeField]
        private float _podMinRadius = 6f;

        [SerializeField]
        private float _podMaxRadius = 11f;

        private WaveWeaponFlow _flow;

        public WaveWeaponFlow Flow => _flow;

        public WeaponCatalog Catalog => _catalog;

        public HeavyFeel HeavyFeel => _heavyFeel;

        public HeavyMount HeavyMount => _heavyMount;

        public HeavyModels HeavyModels => _heavyModels;

        public AmmoPickup AmmoPrefab => _ammoPrefab;

        public SupplyDropPod PodPrefab => _podPrefab;

        public Sprite WeaponCardIcon => _weaponCardIcon;

        public int PistolMaxReserve => _pistolMaxReserve;

        public float AmmoDropChance => _ammoDropChance;

        public float LowAmmoShare => _lowAmmoShare;

        public int PodWaveInterval => _podWaveInterval;

        public float PodMinRadius => _podMinRadius;

        public float PodMaxRadius => _podMaxRadius;

        public bool IsReady => _catalog != null && _heavyMount != null;

        public WaveWeaponFlow CreateFlow(SessionServices services, PlayerController player, HudRoot hud)
        {
            _flow = new WaveWeaponFlow(this, services, player, hud);
            return _flow;
        }

        public GameObject FindPodModel(string weaponId)
        {
            if (_podModels == null || string.IsNullOrEmpty(weaponId))
            {
                return null;
            }

            foreach (var entry in _podModels)
            {
                if (entry.WeaponId == weaponId)
                {
                    return entry.Model;
                }
            }

            return null;
        }

        private void Update() => _flow?.Tick();

        private void OnDestroy() => _flow?.Release();
    }
}
