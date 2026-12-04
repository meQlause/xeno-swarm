using UnityEngine;

namespace ALS.Game
{
    [CreateAssetMenu(menuName = "ALS/Heavy Feel", fileName = "HeavyFeel")]
    public class HeavyFeel : ScriptableObject
    {
        [SerializeField]
        private HeavyFeelEntry[] _entries;

        public HeavyFeelEntry Find(string weaponId)
        {
            foreach (var entry in _entries)
            {
                if (entry.WeaponId == weaponId)
                {
                    return entry;
                }
            }

            return null;
        }
    }
}
