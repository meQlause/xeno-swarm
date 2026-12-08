using ALS.Core;
using UnityEngine;

namespace ALS.Game
{
    [CreateAssetMenu(menuName = "ALS/Item Pickup", fileName = "ItemPickup")]
    public class ItemPickupData : ScriptableObject
    {
        [SerializeField]
        private ItemPrefabEntry[] _prefabs;

        [SerializeField]
        [Min(1)]
        private int _cap = 16;

        [SerializeField]
        private float _height = 0.5f;

        [SerializeField]
        private float _pullRadius = 4f;

        [SerializeField]
        private float _pullSpeed = 12f;

        [SerializeField]
        private float _contactDistance = 0.6f;

        public int Cap => _cap;

        public float Height => _height;

        public float PullRadius => _pullRadius;

        public float PullSpeed => _pullSpeed;

        public float ContactDistance => _contactDistance;

        public GameObject PrefabFor(ItemKind kind)
        {
            foreach (var entry in _prefabs)
            {
                if (entry.Kind == kind)
                {
                    return entry.Prefab;
                }
            }

            return null;
        }
    }
}
