using UnityEngine;

namespace ALS.Weapons
{
    public class HeavyModels : MonoBehaviour
    {
        [SerializeField]
        private HeavyModelEntry[] _models;

        [SerializeField]
        private GameObject[] _pistolParts;

        public void Show(string weaponId)
        {
            var isHeavy = weaponId.Length > 0;
            foreach (var part in _pistolParts)
            {
                part.SetActive(!isHeavy);
            }

            foreach (var entry in _models)
            {
                entry.Model.SetActive(entry.WeaponId == weaponId);
            }
        }
    }
}
