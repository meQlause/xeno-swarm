using UnityEngine;

namespace ALS.Weapons
{
    [CreateAssetMenu(menuName = "ALS/Weapon Catalog", fileName = "WeaponCatalog")]
    public class WeaponCatalog : ScriptableObject
    {
        [SerializeField]
        private string _pistolTitle = "Plasma Pistol";

        [SerializeField]
        private WeaponCategory _pistolCategory = WeaponCategory.Sidearm;

        [SerializeField]
        private SignatureInfo _pistolSignature;

        [SerializeField]
        private int _pistolMagazineSize = 15;

        [SerializeField]
        private int _pistolMaxReserve = 75;

        [SerializeField]
        private float _pistolReloadSeconds = 1.2f;

        [SerializeField]
        private int _pistolRefillPrice = 30;

        [SerializeField]
        private HeavyWeaponData[] _heavies;

        public string PistolTitle => _pistolTitle;

        public WeaponCategory PistolCategory => _pistolCategory;

        public SignatureInfo PistolSignature => _pistolSignature;

        public int PistolMagazineSize => _pistolMagazineSize;

        public int PistolMaxReserve => _pistolMaxReserve;

        public float PistolReloadSeconds => _pistolReloadSeconds;

        public int PistolRefillPrice => _pistolRefillPrice;

        public HeavyWeaponData[] Heavies => _heavies;

        public int IndexOf(string weaponId)
        {
            for (var index = 0; index < _heavies.Length; index++)
            {
                if (_heavies[index].WeaponId == weaponId)
                {
                    return index;
                }
            }

            return -1;
        }

        public HeavyWeaponData Find(string weaponId)
        {
            foreach (var heavy in _heavies)
            {
                if (heavy.WeaponId == weaponId)
                {
                    return heavy;
                }
            }

            return null;
        }
    }
}
