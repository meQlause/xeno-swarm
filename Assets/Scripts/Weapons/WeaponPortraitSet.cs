using UnityEngine;

namespace ALS.Weapons
{
    [CreateAssetMenu(menuName = "ALS/Weapon Portrait Set", fileName = "WeaponPortraitSet")]
    public class WeaponPortraitSet : ScriptableObject
    {
        private const string ResourcePath = "Weapons/WeaponPortraitSet";

        [SerializeField]
        private Material _shading;

        [SerializeField]
        private GameObject _pistol;

        [SerializeField]
        private HeavyModels _heavies;

        public Material Shading => _shading;

        public static WeaponPortraitSet Load() => Resources.Load<WeaponPortraitSet>(ResourcePath);

        public GameObject ModelOf(string weaponId)
        {
            var heavy = _heavies.Find(weaponId);
            return heavy != null ? heavy : _pistol;
        }
    }
}
