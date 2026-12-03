using ALS.Combat;
using ALS.Core;
using ALS.Enemies;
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

        [SerializeField]
        private WaveData _waves;

        [SerializeField]
        private BurrowSpawner _burrows;

        private void Awake()
        {
            var random = new UnityRandomSource();
            var spawner = new PrefabSpawner();
            _weapon.Bind(_player, new DamageRules(random), random, spawner);
            var settings = _waves.ToSettings();
            var rules = new WaveRules(settings);
            _burrows.Bind(new WaveDirector(rules, settings), rules, _player.transform, spawner);
        }
    }
}
