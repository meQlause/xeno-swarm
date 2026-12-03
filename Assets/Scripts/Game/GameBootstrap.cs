using ALS.Combat;
using ALS.Core;
using ALS.Player;
using ALS.Weapons;
using UnityEngine;

namespace ALS.Game
{
    public class GameBootstrap : MonoBehaviour
    {
        [SerializeField]
        private PlayerController _player;

        [SerializeField]
        private WeaponMount _weapon;

        private void Awake()
        {
            var random = new UnityRandomSource();
            _weapon.Bind(_player, new DamageRules(random), random, new PrefabSpawner());
        }
    }
}
