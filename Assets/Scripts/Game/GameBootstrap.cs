using ALS.Combat;
using ALS.Core;
using ALS.Enemies;
using ALS.Player;
using ALS.UI;
using ALS.Weapons;
using UnityEngine;

namespace ALS.Game
{
    public class GameBootstrap : MonoBehaviour
    {
        [SerializeField]
        private PlayerController _player;

        [SerializeField]
        private HealthComponent _playerHealth;

        [SerializeField]
        private WeaponMount _weapon;

        [SerializeField]
        private WaveData _waves;

        [SerializeField]
        private BurrowSpawner _burrows;

        [SerializeField]
        private HudRoot _hud;

        [SerializeField]
        private GameData _data;

        private RunFlow _flow;

        private void Start()
        {
            var random = new UnityRandomSource();
            var spawner = new PrefabSpawner();
            _weapon.Bind(_player, new DamageRules(random), random, spawner);
            var settings = _waves.ToSettings();
            var rules = new WaveRules(settings);
            var director = new WaveDirector(rules, settings);
            _burrows.Bind(director, rules, _player.transform, spawner);
            BindSession(director);
        }

        private void Update()
        {
            _flow.Tick(Time.deltaTime);
        }

        private void BindSession(WaveDirector director)
        {
            var states = new GameStateMachine();
            TimeScaleDriver.Bind(states, new TimeScaleController());
            _flow = new RunFlow(states, new SessionStats(), _hud, _data);
            var health = _playerHealth.Health;
            _flow.Bind(health, director, _burrows);
            new HudPresenter(_hud, _data).Bind(health, director, _burrows);
        }
    }
}
