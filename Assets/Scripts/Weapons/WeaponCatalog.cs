using UnityEngine;

namespace ALS.Weapons
{
    [CreateAssetMenu(menuName = "ALS/Weapon Catalog", fileName = "WeaponCatalog")]
    public class WeaponCatalog : ScriptableObject
    {
        [SerializeField]
        private string _pistolTitle = "Plasma Pistol";

        [SerializeField]
        private SignatureInfo _pistolSignature;

        [SerializeField]
        private HeavyWeaponData[] _heavies;

        public string PistolTitle => _pistolTitle;

        public SignatureInfo PistolSignature => _pistolSignature;

        public HeavyWeaponData[] Heavies => _heavies;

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
