using System;
using ALS.Core;
using UnityEngine;

namespace ALS.Game
{
    [Serializable]
    public struct ItemPrefabEntry
    {
        [SerializeField]
        private ItemKind _kind;

        [SerializeField]
        private GameObject _prefab;

        public ItemKind Kind => _kind;

        public GameObject Prefab => _prefab;
    }
}
